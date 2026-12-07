# Content Size Adjuster

A replacement for Unity's `ContentSizeFitter` that works with nested layouts.

## Why not ContentSizeFitter?

`ContentSizeFitter` resizes during Unity's layout rebuild, and when fitters are nested (a fitted panel inside a fitted list inside a scroll view), the rebuild does not always resolve them in the order they need. The parent can be measured before its children have their final size, so it ends up one frame behind, or wrong until something else marks the layout dirty. Content Size Adjuster resolves the order explicitly: each adjuster sizes its child adjusters first, then rebuilds its own layout and measures itself, so the tree is sized from the inside out in one pass.

<!-- TODO: before/after GIF of a nested layout (ContentSizeFitter vs Content Size Adjuster) -->

## Requirements

- Unity 2021.1 or later
- uGUI (`com.unity.ugui`, installed automatically as a dependency)

## Installation

Add the package to `Packages/manifest.json` with its git URL:

```json
{
  "dependencies": {
    "com.blanket-ghost.content-size-adjuster": "https://github.com/GhostUnderBlanket/content-size-adjuster.git"
  }
}
```

Or in the Package Manager, choose **+ > Add package from git URL** and paste the URL.

## Usage

1. Add **Content Size Adjuster** to a UI object instead of Content Size Fitter, and set **Horizontal Fit** and **Vertical Fit** (Unconstrained, Min Size or Preferred Size).
2. Do the same on any nested objects that should fit their content.
3. On the outermost adjuster, click **Get Child Adjusters**. It fills the child list of that adjuster and of every adjuster nested under it.
4. Click **Adjust Content Size** to preview the result in Edit mode.

At runtime the adjuster updates when it is enabled (if **Auto Adjust On Enable** is on) and when its size changes. After changing content from code, request an update:

```csharp
using BlanketGhost.Tools;

label.text = "Some longer text";
adjuster.AdjustContentSize();            // at the end of this frame (Play mode)
// or
adjuster.AdjustContentSizeImmediate();   // right now (also works in Edit mode)
```

## License

MIT. See [LICENSE](LICENSE).
