using UnityEngine;
using UnityEngine.UI;

namespace LiquidFill
{
    public enum LiquidPattern { Plain, Lava, Sparkle, Stripes }
    public enum LiquidLook { Potion, Water, Lava, Slime, Honey, Galaxy, Soda }

    /// Fills any sprite shape with liquid. The surface stays level when the object tilts, and sloshes when it moves.
    [AddComponentMenu("UI/Effects/Liquid Fill")]
    public class LiquidGraphic : FxGraphic
    {
        [Tooltip("The inside of the container. Only its alpha is used.")] public Sprite Shape;
        [Range(0, 1)] public float Level = 0.6f;
        public Color Surface = new Color(1, 1, 1, 0.6f);
        [Range(0, 1)] public float Bubbles = 0.5f; [Range(0, 3)] public float Waves = 1;
        [Tooltip("How strongly movement tips the liquid")] public float Slosh = 1;
        [Tooltip("How quickly the level follows Level")] public float Follow = 5;
        public LiquidPattern Pattern; [Tooltip("Thick liquids settle quickly and barely slosh")] [Range(0, 1)] public float Thickness = 0.15f;
        /// Ready-made looks. Change any field afterwards.
        public void Apply(LiquidLook k)
        {
            var (body, top, bubbles, waves, thick, pat) = k switch
            {
                LiquidLook.Water => ("2F9BE8", "DDF4FF", 0.15f, 1.2f, 0f, LiquidPattern.Plain), LiquidLook.Lava => ("FF4A12", "FFE36B", 0.25f, 0.5f, 0.75f, LiquidPattern.Lava), LiquidLook.Slime => ("5FCB2C", "E2FF9E", 0.85f, 0.7f, 0.6f, LiquidPattern.Plain),
                LiquidLook.Honey => ("F0A21A", "FFE9A8", 0.12f, 0.25f, 1f, LiquidPattern.Plain), LiquidLook.Galaxy => ("3A1A8C", "FF9BE8", 0f, 0.9f, 0.2f, LiquidPattern.Sparkle), LiquidLook.Soda => ("F2558A", "FFFFFF", 1f, 1.3f, 0f, LiquidPattern.Stripes), _ => ("7B35D9", "E7C8FF", 0.7f, 1f, 0.15f, LiquidPattern.Plain),
            };
            ColorUtility.TryParseHtmlString("#" + body, out var c); color = c; ColorUtility.TryParseHtmlString("#" + top, out c); c.a = 0.8f; Surface = c; Bubbles = bubbles; Waves = waves; Thickness = thick; Pattern = pat; SetVerticesDirty();
        }
        /// What the player sees now, which chases Level.
        public float Shown { get; private set; }
        Spring tip; Vector3 was, speed; float churn, lastAngle; bool started;
        public override Texture mainTexture => Shape ? Shape.texture : base.mainTexture;

        protected override void OnEnable() { base.OnEnable(); Shown = Level; started = false; }
        /// Kick the liquid, for example on a hit. Try 0.5 to 3.
        public void Splash(float power) { tip.Speed += power * (Random.value < 0.5f ? -6 : 6); churn = Mathf.Min(1.5f, churn + Mathf.Abs(power) * 0.5f); }
        protected override void Tick(float dt)
        {
            var p = transform.position; float size = Mathf.Max(1, rectTransform.rect.height * transform.lossyScale.y), angle = transform.eulerAngles.z;
            if (!started) { started = true; was = p; lastAngle = angle; }
            var v = (p - was) / size / Mathf.Max(dt, 0.001f); float turn = Mathf.DeltaAngle(lastAngle, angle);
            tip.Speed += (-(v.x - speed.x) * 1.5f + turn * 0.05f) * Slosh; churn += (Mathf.Abs(v.x - speed.x) * 0.10f + Mathf.Abs(turn) * 0.01f) * Slosh; was = p; speed = v; lastAngle = angle;
            tip.Goal = 0; tip.Value = Mathf.Clamp(tip.Step(dt, Mathf.Lerp(75, 30, Thickness), Mathf.Lerp(2.2f, 11, Thickness)), -0.9f, 0.9f);
            float old = Shown; Shown = Mathf.Lerp(Shown, Level, 1 - Mathf.Exp(-dt * Follow)); churn = Mathf.Min(1.5f, churn + Mathf.Abs(Shown - old) * 3) * Mathf.Exp(-dt * 1.4f);
            SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); var r = GetPixelAdjustedRect(); float level = Application.isPlaying ? Shown : Level;
            Quad(vh, r, color, new Vector4(level, tip.Value, churn, r.width / Mathf.Max(1, r.height)), Linear(Surface), new Vector4(Bubbles, Waves, transform.eulerAngles.z * Mathf.Deg2Rad, (int)Pattern));
        }
    }
}
