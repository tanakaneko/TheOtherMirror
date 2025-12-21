using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickableUI : MonoBehaviour, IPointerClickHandler
{
    public event Action onClick;
    public void OnPointerClick(PointerEventData eventData)
    {
        onClick?.Invoke();
        
    }
}
