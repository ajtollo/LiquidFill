# Liquid Fill

Fills any sprite with liquid that sloshes when the object moves and stays level when it tilts.

![Liquid Fill](docs/LiquidFill-3-tilted.jpg)

The demo is a potion shelf with bottles you can drag.

**[See it moving and read the guide](https://claude.ai/artifact/SzBFzU7QzjyhRjT73rabr7#liquid-fill)**

## Looks

**Potion, Water, Lava, Slime, Honey, Galaxy, Soda.** Each has its own colour, thickness, bubbles and pattern.

## Use it

1. Add **UI > Effects > Liquid Fill** and give it a `Shape` sprite: the inside of your container.
2. Set `Level` from 0 to 1. `Splash(1)` kicks the liquid.
3. `Apply(LiquidLook.Lava)` sets a ready-made look.

**Try changing:** `Thickness`, `Waves` and `Slosh`.

## Which part does what

| File | Job |
|---|---|
| `Assets/LiquidFill/Runtime/LiquidFill.shader` | Shader: surface, foam, bubbles, patterns |
| `Assets/LiquidFill/Runtime/LiquidGraphic.cs` | Motion: a spring reads the object's movement and tips the liquid |

## Get it

- **In another project:** import `Export/LiquidFill.unitypackage`
- **Here:** open this folder in Unity and play `Assets/LiquidFill/Demo/Demo.unity`
- **Rebuild the demo or the package:** use the **Liquid Fill** menu in Unity

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Assets/LiquidFill/Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
