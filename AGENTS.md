# Project Austin / Taking Tina For A Walk - Agent Rules

This is a Unity 6 URP prototype.

## General rules
- Keep diffs small and focused.
- Preserve Unity .meta files.
- Do not edit scenes, prefabs, ProjectSettings, Packages, or Input Actions unless the task explicitly requires it.
- Prefer creating scripts/components and explaining Unity setup steps.
- Use serialized fields for designer-tunable values.
- Avoid hardcoded object names where possible.
- Do not rewrite existing systems unless necessary.
- If integrating with another system, prefer events, public methods, or small adapter components.
- Do not break existing player movement, Tina follow, leash, pull, stamina, or poop systems.

## Unity-specific rules
- Do not create scene objects automatically unless explicitly asked.
- Do not rename or move existing Unity assets unless necessary.
- Do not delete .meta files.
- Do not change ProjectSettings.
- If a manual Unity step is needed, list it at the end instead of editing the scene.

## Final response format
At the end, return:
1. Files changed
2. What was implemented
3. Unity setup steps
4. Assumptions
5. Known risks
6. Suggested test steps
