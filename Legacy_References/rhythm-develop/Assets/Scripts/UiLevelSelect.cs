using System;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class UiLevelSelect : MonoBehaviour
{
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;

    public bool Interactable
    {
        set => normalButton.interactable = hardButton.interactable = value;
    }

    private readonly Subject<Definition.Difficulty> m_SelectSubject = new Subject<Definition.Difficulty>();
    public IObservable<Definition.Difficulty> OnSelect => m_SelectSubject;

    private void Start()
    {
        normalButton.OnClickAsObservable()
            .Subscribe(_ =>
            {
                normalButton.GetComponentInChildren<TMP_Text>().color = new Color32(182,193,125,255);
                m_SelectSubject.OnNext(Definition.Difficulty.Normal);
            })
            .AddTo(this);
        
        hardButton.OnClickAsObservable()
            .Subscribe(_ =>
            {
                hardButton.GetComponentInChildren<TMP_Text>().color = new Color32(182,193,125,255);
                m_SelectSubject.OnNext(Definition.Difficulty.Hard);
            })
            .AddTo(this);
    }
}
