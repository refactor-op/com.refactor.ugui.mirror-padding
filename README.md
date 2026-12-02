# com.refactor.ugui.mirror-padding

`com.refactor.ugui.mirror-padding` is a Unity C# uGUI mesh effect that reflects a Simple Image's edge pixels into configurable padding outside its rect.

## Requirements

- Unity 2023.2 or newer
- `com.unity.ugui` 2.0.0 or newer

## Install

Add this Git URL in Unity Package Manager:

```text
https://github.com/refactor-op/com.refactor.ugui.mirror-padding.git
```

## Usage

Add **UI / Effects / Mirror Padding** to an Image, then set **Padding** and **Max Padding Ratio**.

Only `Image.Type.Simple` with **Use Sprite Mesh** disabled is supported. Other Image types are left unchanged.

`Padding.X` mirrors the left and right edges; `Padding.Y` mirrors the bottom and top edges. Each side is capped to `MaxPaddingRatio` times the corresponding rect axis, with the ratio clamped to 0–1.

## Sample

Import **Mirror Padding Demo** from Package Manager and open `MirrorPaddingDemo.unity`.

## License

MIT
