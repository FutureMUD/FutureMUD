---
title: FutureMUD Terrain Planner & Engine API 2.3.0
summary: Fit a whole map on screen, pan without painting and reach the palette and cell inspector on smaller displays.
date: 2026-12-12
tags: terrain-planner, release
---

The map opens fitted to the available space. Use **Pan** to move around without painting, choose a brush to resume editing, or use **Fit** to centre the whole grid again. On desktop, zoom at the pointer with the mouse wheel or hold Space and drag on the focused canvas.

On narrower screens, open **Palette** for terrain and tags or **Map details** for map settings, cell inspection and exports. Select the coordinates below the canvas to inspect a cell. Press Escape to return to the map.

The combined package still includes the read-only Engine API. Existing plans and terrain-stack exports use the same formats. See the [Autobuilder guide](/docs/builder-guides/autobuilder) for the workflow from painting a plan to importing it into your game.
