using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] 
    private Image[] m_Images = default;
    
    [SerializeField] 
    private Animator[] m_Animators = default;

    [SerializeField] 
    private Sprite[] m_Sprites = default;

    [SerializeField] private bool m_HideUpperDigit = default;

    private RectTransform[] m_RectTransformList;
    private float m_Margin;

    private int m_CurrentScore;

    public int Score
    {
        set
        {
            var prev = m_CurrentScore;

            if (m_HideUpperDigit)
            {
                var digit =Mathf.Max(1, (int) Mathf.Log10(value) + 1);
                for (var i = 0; i < digit; i++)
                {
                    var pos = m_RectTransformList[i].anchoredPosition;
                    pos.x = ((digit -1)/ 2f - i) * m_Margin;
                    m_RectTransformList[i].anchoredPosition = pos;
                }
            }
            
            for (var i = 0; i < m_Images.Length; i++)
            {
                if (m_HideUpperDigit )
                {
                    m_Images[i].gameObject.SetActive(value > 0);
                }

                m_Images[i].sprite = m_Sprites[value % 10];

                if (prev % 10 != value % 10)
                {
                    m_Animators[i].Play(0);
                }
                
                value /= 10;
                prev /= 10;
            }

            m_CurrentScore = value;
        }
    }

    private void Start()
    {
        m_RectTransformList = m_Images.Select(e => (RectTransform)e.transform).ToArray();
        m_Margin = m_RectTransformList[0].anchoredPosition.x 
                   - m_RectTransformList[1].anchoredPosition.x;
    }
}
