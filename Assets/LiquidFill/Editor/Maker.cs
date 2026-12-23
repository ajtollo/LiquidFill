using System;
using LiquidFill.Demo;
using TMPro;
using UnityEngine;
using static LiquidFill.EditorTools.Kit;

namespace LiquidFill.EditorTools
{
    static class Maker
    {
        static float Circle(float x, float y, float r) => new Vector2(x, y).magnitude - r;
        static float Melt(float a, float b, float k) { float h = Mathf.Clamp01(0.5f + 0.5f * (b - a) / k); return Mathf.Lerp(b, a, h) - k * h * (1 - h); }
        static float Flask(float x, float y) => Melt(Circle(x, y + 60, 150), Rounded(x, y - 130, 52, 100, 14), 46);
        static float Heart(float x, float y) { x = Mathf.Abs(x) / 200; y = (y + 160) / 200; float d = y + x > 1 ? new Vector2(x - 0.25f, y - 0.75f).magnitude - 0.35355f : Mathf.Min(new Vector2(x, y - 1).magnitude, (new Vector2(x, y) - Vector2.one * 0.5f * Mathf.Max(x + y, 0)).magnitude) * Mathf.Sign(x - y); return d * 200 - 24; }
        static float Mug(float x, float y) => Rounded(x + 40 , y + 10, 140 - y * -0.04f, 170, 44);
        static float Ring(float x, float y) => Mathf.Abs(Rounded(x - 118, y + 10, 78, 92, 60)) - 13;
        public static void Make()
        {
            Cam.backgroundColor = Hex("F2B8A0"); var c = UI; Color dark = Hex("33203F"); Box(c, "lower wall", 0, -430, 2600, 460, Hex("E58F7B")); Box(c, "shelf", 0, -222, 1720, 46, Hex("7B3F55"), Round, true); Box(c, "shelf edge", 0, -252, 1720, 26, Hex("5C2C46"), Round, true);
            Label(c, "Drag the bottles", 0, 430, 1200, 130, 92, dark);
            var demo = new GameObject("Demo").AddComponent<PotionShelf>(); demo.Vessels = new Vessel[3];
            demo.Vessels[0] = Jar(c, "flask", -520, Flask, "7B35D9", "E7C8FF", 0.62f, 0.8f, dark); demo.Vessels[1] = Jar(c, "heart", 0, Heart, "E32B4B", "FFD0D0", 0.75f, 0.35f, dark); demo.Vessels[2] = Jar(c, "mug", 520, (x, y) => Mug(x, y), "6B3A1E", "F6DDB4", 0.7f, 0.1f, dark, Ring);
            demo.Fill = Btn(c, "Fill", -330, -430, 280, 100, dark, Color.white, 52); demo.Drain = Btn(c, "Drain", 0, -430, 280, 100, dark, Color.white, 52); demo.Shake = Btn(c, "Shake", 330, -430, 280, 100, dark, Color.white, 52); demo.Look = Btn(c, "Look: mixed", 740, -430, 360, 100, Color.white, dark, 44); demo.LookName = demo.Look.GetComponentInChildren<TMP_Text>();
        }
        static Vessel Jar(Transform p, string n, float x, Func<float, float, float> d, string liquid, string foam, float level, float bubbles, Color line, Func<float, float, float> handle = null)
        {
            var inside = Pic(n + "_inside", 512, 512, (a, b) => Solid(-d(a, b) - 9)); 
            var glass = Pic(n + "_jar", 512, 512, (a, b) =>
            {
                float s = d(a, b), rim = Mathf.Abs(s) - 9, h = handle == null ? 1 : Mathf.Max(handle(a, b), -s); float ink = Mathf.Clamp01(0.5f - Mathf.Min(rim, h));
                float shine = Mathf.Clamp01(0.5f - (Mathf.Abs(s + 34) - 7)) * (a < -30 && b > -90 && b < 60 ? 0.75f : 0), body = Mathf.Clamp01(-s) * 0.03f;
                var o = Color.Lerp(Color.white, line, ink); o.a = Mathf.Max(ink, Mathf.Max(shine, body)); return o;
            });
            var root = Box(p, n, x, 30, 460, 460, Color.clear); root.raycastTarget = true; var v = root.gameObject.AddComponent<Vessel>();
            var l = Add<LiquidGraphic>(root.transform, "liquid", 0, 0, 460, 460); l.Shape = inside; l.color = Hex(liquid); l.Surface = Hex(foam); l.Level = level; l.Bubbles = bubbles; l.raycastTarget = false; v.Liquid = l;
            Box(root.transform, "glass", 0, 0, 460, 460, Color.white, glass); return v;
        }
    }
}
