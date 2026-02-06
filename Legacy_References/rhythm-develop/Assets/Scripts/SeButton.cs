using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

// 音付きボタン
public class SeButton : MonoBehaviour
{
    [SerializeField] 
    private AudioClip m_AudioClip = default;

    [SerializeField] private float m_Volume = 0.5f;

    private void Awake()
    {
        var button = GetComponent<Button>();
        if (button == null)
        {
            return;
        }

        var audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.volume = m_Volume;

        audioSource.clip = m_AudioClip;
        audioSource.Stop();

        button.OnClickAsObservable()
            .Subscribe(_ =>
            {
                if (enabled)
                {
                    audioSource.Play();
                }
            })
            .AddTo(this);
    }

    private void Start()
    {
        
    }
}
