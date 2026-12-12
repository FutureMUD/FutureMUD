const instances = new WeakMap();

function key(x, y) { return `${x}:${y}`; }

function resizeCanvas(state) {
	const rect = state.canvas.getBoundingClientRect();
	const ratio = window.devicePixelRatio || 1;
	const width = Math.max(1, Math.floor(rect.width * ratio));
	const height = Math.max(1, Math.floor(rect.height * ratio));
	if (state.canvas.width !== width || state.canvas.height !== height) {
		state.canvas.width = width;
		state.canvas.height = height;
	}
	state.ratio = ratio;
	if (state.fitted && state.width) fitMap(state);
	render(state);
}

function fitMap(state) {
	const width = state.canvas.width / state.ratio - 30;
	const height = state.canvas.height / state.ratio - 24;
	const size = Math.max(.5, Math.min(84, (width - 28) / state.width, (height - 28) / state.height));
	state.zoom = size / state.tileSize;
	state.panX = 30 + (width - state.width * size) / 2;
	state.panY = 24 + (height - state.height * size) / 2;
	state.fitted = true;
}

function zoomAt(state, factor, x, y) {
	const old = state.zoom;
	state.zoom = Math.max(.015, Math.min(4, old * factor));
	state.panX = x - (x - state.panX) * state.zoom / old;
	state.panY = y - (y - state.panY) * state.zoom / old;
	state.fitted = false;
	render(state);
}

export function zoom(canvas, direction) {
	const state = instances.get(canvas);
	if (!state || !state.width) return;
	if (!direction) {
		fitMap(state);
		render(state);
		return;
	}
	zoomAt(state, direction > 0 ? 1.4 : 1 / 1.4,
		(canvas.width / state.ratio + 30) / 2, (canvas.height / state.ratio + 24) / 2);
}

function screenPoint(state, event) {
	const rect = state.canvas.getBoundingClientRect();
	return { x: (event.clientX - rect.left) * state.ratio, y: (event.clientY - rect.top) * state.ratio };
}

function mapPoint(state, point) {
	if (point.x < 30 * state.ratio || point.y < 24 * state.ratio) return null;
	const size = state.tileSize * state.zoom * state.ratio;
	const x = Math.floor((point.x - state.panX * state.ratio) / size);
	const displayY = Math.floor((point.y - state.panY * state.ratio) / size);
	const y = state.height - 1 - displayY;
	return x >= 0 && x < state.width && y >= 0 && y < state.height ? { x, y } : null;
}

function hasVisibleContent(cell) {
	return cell.terrainId !== 0 || (cell.tagIds?.length || 0) > 0;
}

function resetInputState(state) {
	state.strokeGeneration++;
	state.pointerId = null;
	state.stroke.clear();
	state.framePending = false;
	state.painting = false;
	state.panning = false;
	state.lastPaintCoordinate = null;
	state.rectangleStart = null;
}

function queueStroke(state, coordinate) {
	if (!coordinate || state.strokeRevision !== state.mapVersion) return;
	state.stroke.set(key(coordinate.x, coordinate.y), coordinate);
	if (state.framePending) return;
	state.framePending = true;
	const generation = state.strokeGeneration;
	const mapVersion = state.strokeRevision;
	requestAnimationFrame(async () => {
		if (generation !== state.strokeGeneration || mapVersion !== state.mapVersion) return;
		state.framePending = false;
		const coordinates = [...state.stroke.values()];
		state.stroke.clear();
		if (coordinates.length) {
			state.strokePromise = queueDotNet(state, 'HandleCanvasStroke', mapVersion, coordinates);
			await state.strokePromise;
		}
	});
}

function queueDotNet(state, method, ...arguments_) {
	state.strokePromise = state.strokePromise
		.catch(error => console.error('Terrain Planner canvas operation failed.', error))
		.then(() => state.dotnet.invokeMethodAsync(method, ...arguments_));
	return state.strokePromise;
}

function queueStrokeLine(state, coordinate) {
	if (!coordinate) return;
	const start = state.lastPaintCoordinate || coordinate;
	let x = start.x;
	let y = start.y;
	const dx = Math.abs(coordinate.x - start.x);
	const sx = start.x < coordinate.x ? 1 : -1;
	const dy = -Math.abs(coordinate.y - start.y);
	const sy = start.y < coordinate.y ? 1 : -1;
	let error = dx + dy;
	while (true) {
		queueStroke(state, { x, y });
		if (x === coordinate.x && y === coordinate.y) break;
		const twiceError = 2 * error;
		if (twiceError >= dy) { error += dy; x += sx; }
		if (twiceError <= dx) { error += dx; y += sy; }
	}
	state.lastPaintCoordinate = coordinate;
}

function drawGrid(state, context, size, left, top, right, bottom) {
	context.strokeStyle = 'rgba(168, 202, 207, .34)';
	context.lineWidth = Math.max(1, state.ratio * .6);
	context.beginPath();
	for (let x = left; x <= right + 1; x++) {
		const screenX = state.panX * state.ratio + x * size;
		context.moveTo(screenX, state.panY * state.ratio + top * size);
		context.lineTo(screenX, state.panY * state.ratio + (bottom + 1) * size);
	}
	for (let displayY = top; displayY <= bottom + 1; displayY++) {
		const screenY = state.panY * state.ratio + displayY * size;
		context.moveTo(state.panX * state.ratio + left * size, screenY);
		context.lineTo(state.panX * state.ratio + (right + 1) * size, screenY);
	}
	context.stroke();
}

function render(state) {
	const context = state.context;
	const canvas = state.canvas;
	context.clearRect(0, 0, canvas.width, canvas.height);
	context.fillStyle = '#07111b';
	context.fillRect(0, 0, canvas.width, canvas.height);
	if (!state.width || !state.height) return;

	const size = state.tileSize * state.zoom * state.ratio;
	const left = Math.max(0, Math.floor((-state.panX * state.ratio) / size) - 1);
	const right = Math.min(state.width - 1, Math.ceil((canvas.width - state.panX * state.ratio) / size) + 1);
	const top = Math.max(0, Math.floor((-state.panY * state.ratio) / size) - 1);
	const bottom = Math.min(state.height - 1, Math.ceil((canvas.height - state.panY * state.ratio) / size) + 1);

	context.fillStyle = '#142633';
	context.fillRect(state.panX * state.ratio, state.panY * state.ratio, size * state.width, size * state.height);
	for (let displayY = top; displayY <= bottom; displayY++) {
		const y = state.height - 1 - displayY;
		for (let x = left; x <= right; x++) {
			const cell = state.cells.get(key(x, y));
			if (!cell) continue;
			const terrain = state.terrains.get(cell.terrainId);
			const screenX = state.panX * state.ratio + x * size;
			const screenY = state.panY * state.ratio + displayY * size;
			context.fillStyle = terrain?.colour || '#172431';
			context.fillRect(screenX, screenY, size, size);
			if (terrain?.text && size >= 20 * state.ratio) {
				context.fillStyle = '#f7fbff';
				context.font = `600 ${Math.min(14 * state.ratio, size * .38)}px ui-sans-serif, system-ui`;
				context.textAlign = 'center';
				context.textBaseline = 'middle';
				context.fillText(terrain.text, screenX + size / 2, screenY + size / 2, size * .75);
			}
			if (size >= 20 * state.ratio && (cell.up || cell.down)) {
				context.fillStyle = '#ffffff';
				context.font = `700 ${10 * state.ratio}px ui-sans-serif, system-ui`;
				context.textAlign = 'left';
				context.textBaseline = 'top';
				context.fillText(`${cell.up || ''}${cell.down || ''}`, screenX + 2 * state.ratio, screenY + 2 * state.ratio, size - 4 * state.ratio);
			}
			const visibleTags = cell.tagIds.slice(0, 4);
			const marker = Math.min(size * .18, 8 * state.ratio);
			if (size >= 8 * state.ratio) visibleTags.forEach((id, index) => {
				context.fillStyle = state.tags.get(id)?.colour || '#f5a524';
				context.fillRect(screenX + size - marker * (index + 1) - 2 * state.ratio, screenY + size - marker - 2 * state.ratio, marker, marker);
			});
			if (cell.tagIds.length > 4 && size >= 26 * state.ratio) {
				context.fillStyle = '#ffffff';
				context.font = `700 ${9 * state.ratio}px ui-sans-serif, system-ui`;
				context.textAlign = 'right';
				context.textBaseline = 'bottom';
				context.fillText(`+${cell.tagIds.length - 4}`, screenX + size - 2 * state.ratio, screenY + size - marker - 3 * state.ratio);
			}
		}
	}

	if (size >= 5 * state.ratio) drawGrid(state, context, size, left, top, right, bottom);
	if (state.selected) {
		const displayY = state.height - 1 - state.selected.y;
		context.strokeStyle = '#ffffff';
		context.lineWidth = 2 * state.ratio;
		context.strokeRect(state.panX * state.ratio + state.selected.x * size + state.ratio,
			state.panY * state.ratio + displayY * size + state.ratio, size - 2 * state.ratio, size - 2 * state.ratio);
	}

	context.fillStyle = 'rgba(7, 17, 27, .88)';
	context.fillRect(0, 0, canvas.width, 24 * state.ratio);
	context.fillRect(0, 0, 30 * state.ratio, canvas.height);
	context.fillStyle = '#adc5d2';
	const step = Math.max(1, Math.ceil(24 * state.ratio / size));
	context.font = `${10 * state.ratio}px ui-monospace, monospace`;
	context.textAlign = 'center';
	context.textBaseline = 'middle';
	for (let x = left; x <= right; x++) {
		if (x % step) continue;
		context.fillText(String(x), state.panX * state.ratio + (x + .5) * size, 12 * state.ratio);
	}
	context.textAlign = 'right';
	for (let displayY = top; displayY <= bottom; displayY++) {
		const y = state.height - 1 - displayY;
		if (y % step) continue;
		context.fillText(String(y), 25 * state.ratio, state.panY * state.ratio + (displayY + .5) * size);
	}
}

export function initialise(canvas, dotnet) {
	const state = {
		canvas,
		context: canvas.getContext('2d'),
		dotnet,
		width: 0,
		height: 0,
		cells: new Map(),
		terrains: new Map(),
		tags: new Map(),
		tileSize: 30,
		zoom: 1,
		fitted: true,
		pointerId: null,
		panX: 42,
		panY: 34,
		ratio: 1,
		tool: 'paint',
		layer: 'terrain',
		painting: false,
		panning: false,
		spaceDown: false,
		lastPointer: null,
		lastPaintCoordinate: null,
		rectangleStart: null,
		selected: null,
		stroke: new Map(),
		strokePromise: Promise.resolve(),
		mapVersion: 0,
		strokeRevision: 0,
		strokeGeneration: 0,
		framePending: false,
		handlers: {}
	};

	state.handlers.pointerdown = event => {
		if (state.pointerId !== null || event.button > 1) return;
		state.pointerId = event.pointerId;
		canvas.focus({ preventScroll: true });
		canvas.setPointerCapture(event.pointerId);
		const point = screenPoint(state, event);
		state.lastPointer = point;
		if (state.tool === 'pan' || event.button === 1 || state.spaceDown) {
			state.panning = true;
			return;
		}
		if (event.button !== 0) return;
		const coordinate = mapPoint(state, point);
		if (!coordinate) return;
		state.selected = coordinate;
		queueDotNet(state, 'SelectCell', state.mapVersion, coordinate);
		if (state.tool === 'rectangle') {
			state.rectangleStart = { coordinate, mapVersion: state.mapVersion };
		} else {
			state.painting = true;
			state.lastPaintCoordinate = coordinate;
			state.strokeRevision = state.mapVersion;
			queueDotNet(state, 'BeginCanvasStroke', state.strokeRevision);
			queueStroke(state, coordinate);
		}
		render(state);
	};
	state.handlers.pointermove = event => {
		if (event.pointerId !== state.pointerId) return;
		const point = screenPoint(state, event);
		if (state.panning && state.lastPointer) {
			state.fitted = false;
			state.panX += (point.x - state.lastPointer.x) / state.ratio;
			state.panY += (point.y - state.lastPointer.y) / state.ratio;
			state.lastPointer = point;
			render(state);
			return;
		}
		state.lastPointer = point;
		if (state.painting && state.tool === 'paint' || state.painting && state.tool === 'erase') {
			queueStrokeLine(state, mapPoint(state, point));
		}
	};
	state.handlers.pointerup = event => {
		if (event.pointerId !== state.pointerId) return;
		state.pointerId = null;
		const point = screenPoint(state, event);
		const completedPaintStroke = state.painting;
		if (state.rectangleStart && event.type === 'pointerup') {
			const end = mapPoint(state, point);
			if (end && state.rectangleStart.mapVersion === state.mapVersion) {
				queueDotNet(state, 'HandleCanvasRectangle', state.rectangleStart.mapVersion,
					state.rectangleStart.coordinate, end);
			}
		}
		state.rectangleStart = null;
		state.painting = false;
		state.lastPaintCoordinate = null;
		if (completedPaintStroke) {
			const mapVersion = state.strokeRevision;
			requestAnimationFrame(() => {
				if (mapVersion === state.mapVersion) queueDotNet(state, 'EndCanvasStroke', mapVersion);
			});
		}
		state.panning = false;
	};
	state.handlers.pointercancel = state.handlers.pointerup;
	state.handlers.lostpointercapture = state.handlers.pointerup;
	state.handlers.blur = () => { state.spaceDown = false; };
	state.handlers.wheel = event => {
		event.preventDefault();
		const point = screenPoint(state, event);
		zoomAt(state, event.deltaY < 0 ? 1.12 : 1 / 1.12, point.x / state.ratio, point.y / state.ratio);
	};
	state.handlers.keydown = event => {
		if (event.code === 'Space') { state.spaceDown = true; event.preventDefault(); }
		if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'z') {
			event.preventDefault();
			state.dotnet.invokeMethodAsync('HandleShortcut', event.shiftKey ? 'redo' : 'undo');
		}
		if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'y') {
			event.preventDefault();
			state.dotnet.invokeMethodAsync('HandleShortcut', 'redo');
		}
		if (state.selected && ['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown'].includes(event.key)) {
			event.preventDefault();
			const next = { ...state.selected };
			if (event.key === 'ArrowLeft') next.x--;
			if (event.key === 'ArrowRight') next.x++;
			if (event.key === 'ArrowUp') next.y++;
			if (event.key === 'ArrowDown') next.y--;
			if (next.x >= 0 && next.x < state.width && next.y >= 0 && next.y < state.height) {
				state.selected = next;
				queueDotNet(state, 'SelectCell', state.mapVersion, next);
				render(state);
			}
		}
	};
	state.handlers.keyup = event => { if (event.code === 'Space') state.spaceDown = false; };
	state.handlers.contextmenu = event => event.preventDefault();

	for (const [name, handler] of Object.entries(state.handlers)) canvas.addEventListener(name, handler);
	state.resizeObserver = new ResizeObserver(() => resizeCanvas(state));
	state.resizeObserver.observe(canvas);
	instances.set(canvas, state);
	resizeCanvas(state);
}

export function setMap(canvas, model) {
	const state = instances.get(canvas);
	if (!state) return;
	if (model.version < state.mapVersion) return;
	if (model.version !== state.mapVersion) resetInputState(state);
	state.mapVersion = model.version;
	state.selected = model.selected;
	if (state.width !== model.width || state.height !== model.height) state.fitted = true;
	state.width = model.width;
	state.height = model.height;
	if (state.fitted) fitMap(state);
	state.cells = new Map(model.cells.map(cell => [key(cell.x, cell.y), cell]));
	state.terrains = new Map(model.terrains.map(terrain => [terrain.id, terrain]));
	state.tags = new Map(model.tags.map(tag => [tag.id, tag]));
	render(state);
}

export function updateCells(canvas, mapVersion, cells) {
	const state = instances.get(canvas);
	if (!state || mapVersion !== state.mapVersion) return;
	for (const cell of cells) {
		if (hasVisibleContent(cell)) state.cells.set(key(cell.x, cell.y), cell);
		else state.cells.delete(key(cell.x, cell.y));
	}
	render(state);
}

export function setInteraction(canvas, layer, tool) {
	const state = instances.get(canvas);
	if (!state) return;
	state.layer = layer;
	state.tool = tool;
	state.canvas.style.cursor = tool === 'pan' ? 'grab' : tool === 'eyedropper' ? 'copy' : tool === 'erase' ? 'cell' : 'crosshair';
}

export function selectCell(canvas, coordinate) {
	const state = instances.get(canvas);
	if (!state) return;
	state.selected = coordinate;
	render(state);
}

export function dispose(canvas) {
	const state = instances.get(canvas);
	if (!state) return;
	state.resizeObserver.disconnect();
	for (const [name, handler] of Object.entries(state.handlers)) canvas.removeEventListener(name, handler);
	instances.delete(canvas);
}
