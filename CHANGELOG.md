# Changelog

## [1.1.0]

### Added
- `AdjustContentSizeImmediate()`, which adjusts right away and works in Edit mode.
- XML doc comments on the public API.

### Changed
- Minimum Unity version is now 2021.1 (the code uses `UnityEngine.Pool`).
- The package depends on `com.unity.ugui`, and both assemblies reference `UnityEngine.UI`, so it compiles in a clean project.
- `GetChildAdjusters()` collects only the nearest adjusters below this one. Each child adjusts its own subtree, so deep trees are no longer sized several times per pass.
- The inspector's "Get Child Adjusters" button fills the lists of nested adjusters too, supports multi-select and is undoable.
- The inspector's "Adjust Content Size" button works in Edit mode, supports multi-select and is undoable.
- `LayoutUtility` is renamed to the internal `AdjusterLayoutUtility`, so it no longer clashes with `UnityEngine.UI.LayoutUtility`.
- Repeated calls to `AdjustContentSize()` in one frame start one coroutine instead of two, and `WaitForEndOfFrame` is cached.

### Fixed
- Child adjusters are adjusted even when this adjuster's axis is Unconstrained.
- Destroyed child adjusters and a null child list no longer throw.

## [1.0.0]

- First release.
