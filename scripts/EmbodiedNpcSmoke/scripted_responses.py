"""Loopback Responses protocol fixture. Only explicit operator plans choose actions."""
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import json
import socket
import argparse
from pathlib import Path
import threading
import time

TRACE = None
LOCK = threading.Lock()
STATE = {"label": "idle", "plan": [], "index": 0, "requests": 0, "errors": []}
GROUPS = {"inspect": "senses", "move": "movement", "get": "objects", "open": "objects",
          "emote": "communication", "speak": "communication", "curriculum": "knowledge",
          "lesson": "knowledge", "callback": "integrations"}


def log(value):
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


def resolve(value, body):
    if isinstance(value, list):
        return [resolve(entry, body) for entry in value]
    if not isinstance(value, str) or not value.startswith("@find:"):
        return value
    needle = value[len("@find:"):].casefold()
    observations = [entry.get("content") for entry in body.get("input", []) if entry.get("role") == "user"]
    scene = json.loads(observations[-1])["scene"] if observations else {}
    candidates = [record for record in scene.get("targets", [])
                  if needle in record["name"].casefold()]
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


def choose_step(entry, inputs):
    """Choose a scripted branch from the most recent matching *game* receipt."""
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
        self.end_headers()
        try:
            self.wfile.write(encoded)
        except (BrokenPipeError, ConnectionResetError, ConnectionAbortedError):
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
                    STATE.update(label=body["label"], plan=body["plan"], index=0, errors=[])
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
                entry = STATE["plan"][STATE["index"]] if STATE["index"] < len(STATE["plan"]) else {"name": "wait", "arguments": {"seconds": 0}}
                entry = choose_step(entry, body.get("input", []))
                if "http_status" in entry:
                    STATE["index"] += 1
                    self.reply(int(entry["http_status"]), {"error": {"message": "Scripted provider failure", "type": "fixture_error"}})
                    return
                name = entry["name"]
                discovery = name not in offered and "discover" in offered and name in GROUPS
                if discovery:
                    name = "discover"
                    arguments = defaults(offered[name]) | {"group": GROUPS[entry["name"]]}
                else:
                    if name not in offered:
                        raise ValueError("Planned tool unavailable: " + name + "; offered " + ",".join(offered))
                    arguments = defaults(offered[name]) | {key: resolve(value, body) for key, value in entry.get("arguments", {}).items()}
                    if STATE["index"] < len(STATE["plan"]):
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
    options = parser.parse_args()
    TRACE = options.trace
    server = FixtureServer(("127.0.0.1", options.port), Handler)
    print(f"READY mock 127.0.0.1:{options.port}", flush=True)
    server.serve_forever()
