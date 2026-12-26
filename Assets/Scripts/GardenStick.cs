using UnityEngine;
using UnityEngine.EventSystems;

public class GardenStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform ring;
    public RectTransform knob;
    public Vector2 Direction { get; private set; }

    int? finger;
    Vector2 home;

    void Awake()
    {
        home = ring.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData data)
    {
        if (finger.HasValue || data.button != PointerEventData.InputButton.Left)
            return;

        finger = data.pointerId;
        // Если палец далеко от круга, переносим джойстик под него.
        if (!RectTransformUtility.RectangleContainsScreenPoint(ring, data.position))
            ring.position = data.position;
        OnDrag(data);
    }

    public void OnDrag(PointerEventData data)
    {
        if (finger != data.pointerId)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(ring, data.position, null, out Vector2 offset);
        float radius = ring.rect.width * 0.4f;
        knob.anchoredPosition = Vector2.ClampMagnitude(offset, radius);
        Direction = offset.magnitude < radius * 0.18f ? Vector2.zero : knob.anchoredPosition / radius;
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (finger == data.pointerId)
            ResetStick();
    }

    void OnDisable()
    {
        ResetStick();
    }

    void ResetStick()
    {
        finger = null;
        Direction = Vector2.zero;
        knob.anchoredPosition = Vector2.zero;
        ring.anchoredPosition = home;
    }
}
