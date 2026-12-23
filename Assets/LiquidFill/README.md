# Liquid Fill

Fills any sprite with liquid that sloshes when the object moves and stays level when it tilts.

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
| `Runtime/LiquidFill.shader` | Shader: surface, foam, bubbles, patterns |
| `Runtime/LiquidGraphic.cs` | Motion: a spring reads the object's movement and tips the liquid |

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
