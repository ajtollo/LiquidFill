using UnityEngine;
using UnityEngine.EventSystems;

namespace LiquidFill.Demo
{
    /// Drag it: it leans the way it is thrown and springs home when you let go.
    public class Vessel : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public LiquidGraphic Liquid; RectTransform rt; Vector2 home, goal, at, vel; float lean, leanVel, extra; bool held;
        void Awake() { rt = (RectTransform)transform; home = goal = at = rt.anchoredPosition; }
        public void OnBeginDrag(PointerEventData e) => held = true;
        public void OnDrag(PointerEventData e) => goal += e.delta / GetComponentInParent<Canvas>().rootCanvas.scaleFactor;
        public void OnEndDrag(PointerEventData e) => Let();
        public void Hold(Vector2 p, float angle) { held = true; goal = p; extra = angle; }
        public void Let() { held = false; goal = home; extra = 0; }
        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.033f); vel += ((goal - at) * (held ? 400 : 130) - vel * (held ? 34 : 13)) * dt; at += vel * dt;
            float want = Mathf.Clamp(-vel.x * 0.03f, -65, 65) + extra; leanVel += ((want - lean) * 160 - leanVel * 14) * dt; lean += leanVel * dt;
            rt.anchoredPosition = at; rt.localEulerAngles = new Vector3(0, 0, lean);
        }
    }
}
