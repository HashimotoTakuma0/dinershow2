using System;
using UnityEngine;

public class TitleImage : MonoBehaviour
{
    [SerializeField] 
    private Canvas m_Canvas;

    [SerializeField] 
    private RectTransform m_RectTransform;

    private void Start()
    {
        var rect = m_RectTransform.rect;
        var rate = (m_Canvas.pixelRect.width - 100) / rect.width;
        rect.width *= rate;
        rect.height *= rate;
        m_RectTransform.sizeDelta = new Vector2(rect.width, rect.height);
    }
}
