---
title: FutureMUD Database Seeder 3.12.0
summary: Adds an installer review step for protected anatomy, updates stock materials, and includes the new world database schema.
date: 2026-12-09
tags: seeder, release, upgrade
---

## World setup and installer safety

- The bundled blank database includes the schema for economic history, scripted questionnaires, and anatomy change packages.
- If an installer step would make a protected anatomy change, it rolls back and, where possible, leaves a proposal for an administrator to review in the Engine.
- Stock animals now keep their body-part groups across startup. The Mythical Animal Seeder limits body updates to the custom bodies it owns.

## Stock materials and combat

- New worlds get revised stock solids, liquids, and gases. The updated values affect how much water materials hold, how much liquids weigh, and how substances are classified. The installer also recognises older spellings of stock air.
- Fixed the stock formula for breaking out of a grapple and corrected wording in stock combat messages.
