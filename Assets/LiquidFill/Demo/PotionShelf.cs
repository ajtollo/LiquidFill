using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LiquidFill.Demo
{
    /// Three containers on a shelf: drag them around, shake them, pour one into another.
    public class PotionShelf : MonoBehaviour, ITour
    {
        public Vessel[] Vessels; public Button Fill, Drain, Shake, Look; public TMPro.TMP_Text LookName; int look;
        public void SetLook(int k) { look = k; for (int i = 0; i < Vessels.Length; i++) Vessels[i].Liquid.Apply((LiquidLook)k); LookName.text = "Look: " + (LiquidLook)k; foreach (var v in Vessels) v.Liquid.Splash(0.8f); }
        void Start() { int n = Enum.GetNames(typeof(LiquidLook)).Length; Look.onClick.AddListener(() => SetLook((look + 1) % n)); Fill.onClick.AddListener(() => All(0.25f)); Drain.onClick.AddListener(() => All(-0.25f)); Shake.onClick.AddListener(() => { foreach (var v in Vessels) v.Liquid.Splash(2.4f); }); }
        void All(float d) { foreach (var v in Vessels) v.Liquid.Level = Mathf.Clamp01(v.Liquid.Level + d); }
        public IEnumerator Tour(Func<string, IEnumerator> shot)
        {
            yield return shot("LiquidFill-1-shelf"); Shake.onClick.Invoke(); yield return new WaitForSecondsRealtime(0.22f); yield return shot("LiquidFill-2-shaken");
            Vessels[0].Hold(new Vector2(-240, 160), 58); yield return new WaitForSecondsRealtime(0.7f); yield return shot("LiquidFill-3-tilted"); Vessels[0].Let(); yield return new WaitForSecondsRealtime(1); 
            for (int i = 1; i < Enum.GetNames(typeof(LiquidLook)).Length; i++) { SetLook(i); yield return new WaitForSecondsRealtime(0.9f); yield return shot("LiquidFill-look-" + (LiquidLook)i); }
        }
    }
}
