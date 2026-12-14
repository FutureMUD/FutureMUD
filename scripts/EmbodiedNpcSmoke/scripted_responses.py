"""Loopback Responses protocol fixture. Only explicit operator plans choose actions."""
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import json
import socket
import argparse
from pathlib import Path
import threading
import time

TRACE = None
SUMMARY = None
LOCK = threading.Lock()
STATE = {"label": "idle", "plan": [], "index": 0, "requests": 0, "errors": []}
GROUPS = {"inspect": "senses", "move": "movement", "get": "objects", "open": "objects",
          "emote": "communication", "speak": "communication", "curriculum": "knowledge",
          "lesson": "knowledge", "callback": "integrations",
          "put": "objects", "drop": "objects", "give": "objects", "study": "knowledge",
          "offer_to_guide": "movement", "join_as_follower": "movement", "end_travel": "movement"}


def log(value):
    value["time"] = time.time()
    if SUMMARY:
        request = value.get("request", {})
        safe = {key: value.get(key) for key in ("number", "label", "time", "plan_index", "http_status")}
        safe.update(model=request.get("model"), selected=value.get("selected", {}).get("name"),
                    offered=list(tools(request)), error="error" in value,
                    request_bytes=len(json.dumps(request, ensure_ascii=False).encode("utf-8")))
        with SUMMARY.open("a", encoding="utf-8") as stream:
            stream.write(json.dumps(safe) + "\n")
    if TRACE:
        with TRACE.open("a", encoding="utf-8") as stream:
            stream.write(json.dumps(value, ensure_ascii=False) + "\n")


def tools(body):
    result = {}
    for entry in body.get("tools", []):
        schema = entry.get("function", entry)
        if "name" in schema:
            result[schema["name"]] = schema
    return result


def resolve(value, body, schema=None):
    if isinstance(value, list):
        return [resolve(entry, body) for entry in value]
    if isinstance(value, str) and value.startswith("@option:"):
        return schema["enum"][int(value.split(":")[1])]
    if not isinstance(value, str) or not value.startswith("@find:"):
        return value
    needle = value[len("@find:"):].casefold()
    observations = [entry.get("content") for entry in body.get("input", []) if entry.get("role") == "user"]
    scene = json.loads(observations[-1])["scene"] if observations else {}
    candidates = [record for record in scene.get("targets", [])
                  if needle in record["name"].casefold()
                  and (not schema or "enum" not in schema or record["handle"] in schema["enum"])]
    if not candidates:
        raise ValueError("No current handle matches fixture selector " + value)
    if len(candidates) > 1:
        raise ValueError("Ambiguous fixture selector " + value)
    return candidates[0]["handle"]


def defaults(schema):
    result = {}
    properties = schema.get("parameters", {}).get("properties", {})
    for name in schema.get("parameters", {}).get("required", []):
        field = properties[name]
        if field.get("enum"):
            result[name] = field["enum"][0]
        elif field.get("type") == "integer":
            result[name] = 0
        elif field.get("type") == "array":
            result[name] = []
        elif field.get("type") == "boolean":
            result[name] = False
        else:
            result[name] = ""
    return result


def choose_step(entry, inputs, offered=None):
    """Choose a scripted branch from the most recent matching *game* receipt."""
    if "if_offered" in entry:
        return entry["then"] if entry["if_offered"] in (offered or {}) else entry["else"]
    condition = entry.get("if_result")
    if condition is None:
        return entry
    calls = {item.get("call_id"): item.get("name") for item in inputs if item.get("type") == "function_call"}
    for item in reversed(inputs):
        if item.get("type") != "function_call_output" or calls.get(item.get("call_id")) != condition["tool"]:
            continue
        receipt = json.loads(item["output"])
        matched = (receipt.get("success") is condition["success"] and
                   condition.get("contains", "").casefold() in receipt.get("message", "").casefold())
        return entry["then"] if matched else entry["else"]
    return entry["else"]


class Handler(BaseHTTPRequestHandler):
    def log_message(self, *args):
        return

    def reply(self, code, body):
        encoded = json.dumps(body).encode("utf-8")
        self.send_response(code)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(encoded)))
        try:
            self.end_headers()
            self.wfile.write(encoded)
        except (BrokenPipeError, ConnectionResetError, ConnectionAbortedError):
            # Cancellation tests can close the connection before even the headers are flushed.
            pass

    def do_GET(self):
        if self.path != "/state":
            self.reply(404, {})
            return
        with LOCK:
            self.reply(200, STATE)

    def do_POST(self):
        try:
            if self.client_address[0] != "127.0.0.1":
                raise ValueError("Loopback only")
            length = int(self.headers.get("Content-Length", "0"))
            if not 0 < length <= 2_000_000:
                raise ValueError("Expected a bounded JSON request")
            body = json.loads(self.rfile.read(length))
            if self.path == "/fixture":
                with LOCK:
                    STATE.update(label=body["label"], plan=body["plan"], index=0, errors=[],
                                 fallback=body.get("fallback"), start=STATE["requests"])
                self.reply(200, {"status": "configured"})
                return
            if self.path != "/v1/responses":
                self.reply(404, {})
                return
            authorization = self.headers.get("Authorization", "").lower()
            if authorization != "bearer fixture-only":
                raise ValueError("Expected fixed fixture authorization")
            with LOCK:
                STATE["requests"] += 1
                number = STATE["requests"]
                offered = tools(body)
                current = STATE["index"] < len(STATE["plan"])
                entry = STATE["plan"][STATE["index"]] if current else STATE.get("fallback") or {"name": "wait"}
                entry = choose_step(entry, body.get("input", []), offered)
                if "http_status" in entry:
                    if current:
                        STATE["index"] += 1
                    log({"number": number, "label": STATE["label"], "plan_index": STATE["index"],
                         "request": body, "http_status": int(entry["http_status"])})
                    self.reply(int(entry["http_status"]), {"error": {"message": "Scripted provider failure", "type": "fixture_error"}})
                    return
                name = entry["name"]
                group = entry.get("group") or ("patrol" if name.startswith("patrol_") else
                                               "court" if name.startswith("court_") else
                                               "advocacy" if name.startswith("advocate_") else GROUPS.get(name))
                discovery = (name not in offered and "discover" in offered and group is not None
                             and not entry.get("unavailable"))
                if discovery:
                    name = "discover"
                    arguments = defaults(offered[name]) | {"group": group}
                else:
                    if name not in offered and not entry.get("unavailable"):
                        raise ValueError("Planned tool unavailable: " + name + "; offered " + ",".join(offered))
                    schema = offered.get(name, {})
                    fields = schema.get("parameters", {}).get("properties", {})
                    arguments = defaults(schema) | {key: resolve(value, body, fields.get(key))
                                                    for key, value in entry.get("arguments", {}).items()}
                    if current:
                        STATE["index"] += 1
                delay = float(entry.get("delay_seconds", 0)) if not discovery else 0
                log({"number": number, "label": STATE["label"], "plan_index": STATE["index"],
                     "request": body, "selected": {"name": name, "arguments": arguments},
                     "fixture_authorization": True, "discovery": discovery})
            if delay:
                time.sleep(delay)
            call_id = "fixture_call_" + str(number)
            self.reply(200, {"id": "fixture_response_" + str(number), "object": "response",
                             "created_at": int(time.time()), "status": "completed", "model": body.get("model", "fixture"),
                             "output": [{"type": "function_call", "id": "fixture_fc_" + str(number),
                                         "call_id": call_id, "name": name, "arguments": json.dumps(arguments),
                                         "status": "completed"}],
                             "usage": {"input_tokens": 120, "output_tokens": 30, "total_tokens": 150}})
        except Exception as error:
            with LOCK:
                STATE["errors"].append(str(error))
                log({"error": str(error), "path": self.path})
            self.reply(400, {"error": {"message": str(error), "type": "fixture_error"}})


class FixtureServer(ThreadingHTTPServer):
    allow_reuse_address = False
    allow_reuse_port = False

    def server_bind(self):
        if hasattr(socket, "SO_EXCLUSIVEADDRUSE"):
            self.socket.setsockopt(socket.SOL_SOCKET, socket.SO_EXCLUSIVEADDRUSE, 1)
        super().server_bind()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--port", type=int, default=4507)
    parser.add_argument("--trace", type=Path, help="Append synthetic requests and outcomes to this JSONL file")
    parser.add_argument("--summary", type=Path, help="Write timings and tool names only, omitting private content")
    parser.add_argument("--stop-file", type=Path, help="Stop when this local path exists")
    options = parser.parse_args()
    SUMMARY = options.summary
    TRACE = options.trace
    server = FixtureServer(("127.0.0.1", options.port), Handler)
    print(f"READY mock 127.0.0.1:{options.port}", flush=True)
    server.timeout = 0.5
    with server:
        while not options.stop_file or not options.stop_file.exists():
            server.handle_request()
