# Blocking

Unity 2025-B GameJam project code archive for portfolio review.

This repository contains the C# source files from `D:\UnityProject\2025-B-GameJam` that appeared in commits authored by `koori0831 <fuyunokoori0831@gmail.com>`. Unity scenes, prefabs, ScriptableObject assets, imported packages, and other binary/media assets were intentionally omitted so the repository stays focused on readable code.

## Source

- Original project: `D:\UnityProject\2025-B-GameJam`
- Contribution author filter: `koori0831`
- Snapshot date: 2026-05-07
- Code root: `Source/Assets/Work`
- Files included: 50 C# files

## Main Contributions

- Enemy runtime: enemy base behavior, pooling integration, buffs, spawn control, boss data, target selection, hit feedback, and resource reward flow.
- Infinity mode: timer-driven survival mode loop, game-over popup flow, best score persistence, and scene transition handling.
- UI architecture: R3-based model/presenter/view code for resources, timer, popup, tower info, buy button, boss HP, and best score display.
- Stage and tutorial flow: stage select UI, tutorial steps, tutorial resource setup, and stage transition support.
- Gameplay integration: tower purchase/resource interactions, camera feedback events, build tile/map helper integration, projectile-side interactions, and settings UI support.

## Layout

```text
Source/
  Assets/
    Work/
      Enemy/
      InfinityMode/
      UI/
      Level/
      Events/
      CJW/
      JES/
      EJY/
```

The directory structure mirrors the original Unity project paths so dependencies and namespaces remain easy to trace.

Four files that no longer existed in the source working tree were restored from their last add/modify commit because they were part of the `koori0831` authored code history.
