using System;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LicenseSceneController : MonoBehaviour
{ 
    [SerializeField] private Button m_BackButton;

    private void Start()
    {
        m_BackButton.OnClickAsObservable()
            .Subscribe(_ =>
            {
                SceneManager.LoadScene("title");
            })
            .AddTo(this);
    }
}
