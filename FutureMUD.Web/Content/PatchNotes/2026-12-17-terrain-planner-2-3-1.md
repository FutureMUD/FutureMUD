---
title: FutureMUD Terrain Planner & Engine API 2.3.1
summary: Updates preserve shared settings and leave the existing Caddy configuration in place.
date: 2026-12-17
tags: terrain-planner, release
---

The Windows and Linux installers now recognise an active installation by its `current` link. When switching versions, they keep the shared settings and leave Caddy alone, even when an older updater passes in a hostname or Caddy paths.

The planner also logs more detail when the browser cannot initialise the map or complete a canvas operation.
