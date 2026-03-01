using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DirectionalScrollRect : ScrollRect
{
    private bool routeToParent = false;

    public override void OnInitializePotentialDrag(PointerEventData eventData)
    {
        base.OnInitializePotentialDrag(eventData);
        routeToParent = false;
        if (horizontal && !vertical && Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y))
        {
            // Horizontal-only scroll, vertical drag → pass to parent
            routeToParent = false;
        }
        else if (vertical && !horizontal && Mathf.Abs(eventData.delta.y) > Mathf.Abs(eventData.delta.x))
        {
            // Vertical-only scroll, horizontal drag → pass to parent
            routeToParent = false;
        }
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if (!horizontal && Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y))
        {
            routeToParent = true;
        }
        else if (!vertical && Mathf.Abs(eventData.delta.y) > Mathf.Abs(eventData.delta.x))
        {
            routeToParent = true;
        }

        if (routeToParent)
        {
            PassEventToParent(eventData, ExecuteEvents.beginDragHandler);
        }
        else
        {
            base.OnBeginDrag(eventData);
        }
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (routeToParent)
        {
            PassEventToParent(eventData, ExecuteEvents.dragHandler);
        }
        else
        {
            base.OnDrag(eventData);
        }
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        if (routeToParent)
        {
            PassEventToParent(eventData, ExecuteEvents.endDragHandler);
        }
        else
        {
            base.OnEndDrag(eventData);
        }

        routeToParent = false;
    }
    
    private void PassEventToParent<T>(PointerEventData data, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
    {
        Transform parent = transform.parent;
        while (parent != null)
        {
            if (ExecuteEvents.CanHandleEvent<T>(parent.gameObject))
            {
                ExecuteEvents.Execute(parent.gameObject, data, function);
                break;
            }
            parent = parent.parent;
        }
    }
}