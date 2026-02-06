using System;
using UnityEngine;
using UniRx;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectSceneController : MonoBehaviour
{
    [SerializeField] private MusicSelectScrollRect m_MusicSelectScrollRect;

    [SerializeField] private Button m_BackButton;
    
    private void Start()
    {
        FadeController.Instance.FadeInAsync().Subscribe();

        m_MusicSelectScrollRect.OnSelected
            .SelectMany(_ => FadeController.Instance.FadeOutAsync())
            .Subscribe(_ => { SceneManager.LoadSceneAsync("main").AsAsyncOperationObservable(); })
            .AddTo(this);

        m_BackButton.OnClickAsObservable()
            .Subscribe(_ => { SceneManager.LoadSceneAsync("title").AsAsyncOperationObservable(); })
            .AddTo(this);
    }
}
