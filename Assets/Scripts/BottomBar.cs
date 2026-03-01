using System;
using UnityEngine;

public class BottomBar : MonoBehaviour
{
    public static Action<int> OnSnapToPage;

    public void SnapToPage(int index)
    {
        OnSnapToPage?.Invoke(index);
    }
}
