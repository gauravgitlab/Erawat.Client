using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HorizontalSnapScroll : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public ScrollRect scrollRect;
    public RectTransform contentPanel;
    public float snapSpeed = 10f;
    public float swipeThreshold = 0.05f; // how far you need to swipe to trigger page change

    private int pageCount;
    private float[] pagePositions;
    private bool isDragging = false;
    private float targetPosition;

    private float startDragPosition;

    void Start()
    {
        pageCount = contentPanel.childCount;
        pagePositions = new float[pageCount];

        for (int i = 0; i < pageCount; i++)
        {
            pagePositions[i] = pageCount == 1 ? 0f : (float)i / (pageCount - 1);
        }

        targetPosition = scrollRect.horizontalNormalizedPosition;
        
        SnapToPage(2);
        
        BottomBar.OnSnapToPage += SnapToPage;
    }

    void Update()
    {
        if (!isDragging)
        {
            scrollRect.horizontalNormalizedPosition = Mathf.Lerp(
                scrollRect.horizontalNormalizedPosition,
                targetPosition,
                Time.deltaTime * snapSpeed
            );
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        startDragPosition = scrollRect.horizontalNormalizedPosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;

        float dragDelta = scrollRect.horizontalNormalizedPosition - startDragPosition;

        int currentIndex = GetClosestPageIndex(startDragPosition);

        if (Mathf.Abs(dragDelta) > swipeThreshold)
        {
            if (dragDelta > 0f && currentIndex < pageCount - 1)
                currentIndex++;
            else if (dragDelta < 0f && currentIndex > 0)
                currentIndex--;
        }

        targetPosition = pagePositions[currentIndex];
    }

    int GetClosestPageIndex(float pos)
    {
        float minDist = Mathf.Abs(pos - pagePositions[0]);
        int index = 0;

        for (int i = 1; i < pagePositions.Length; i++)
        {
            float dist = Mathf.Abs(pos - pagePositions[i]);
            if (dist < minDist)
            {
                minDist = dist;
                index = i;
            }
        }

        return index;
    }

    private void SnapToPage(int index)
    {
        if (index >= 0 && index < pageCount)
        {
            targetPosition = pagePositions[index];
        }
    }
}
