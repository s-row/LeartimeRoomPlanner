using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class EventTriggerListener : EventTrigger
{
    public Action<GameObject> onPointerDown;
    public Action<GameObject> onPointerUp;

    public static EventTriggerListener Get(GameObject go)
    {
        EventTriggerListener listener = go.GetComponent<EventTriggerListener>();
        if (listener == null) listener = go.AddComponent<EventTriggerListener>();
        return listener;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        onPointerDown?.Invoke(gameObject);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        onPointerUp?.Invoke(gameObject);
    }
}
