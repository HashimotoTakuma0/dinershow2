using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class FadeController : MonoBehaviour
{
    private static FadeController m_Instance;
    
    [SerializeField] 
    private Animator m_Animator;

    [SerializeField] private Image m_MaskImage;

    [SerializeField] private Sprite[] m_MaskSprites;

    public static FadeController Instance
    {
        get
        {
            if (m_Instance == null)
            {
                Load();
            }

            return m_Instance;
        }
    }

    public static void Load()
    {
        if (m_Instance != null)
        {
            return;
        }
        m_Instance = Instantiate( Resources.Load<FadeController>("fade_controller"));
        m_Instance.gameObject.SetActive(false);
        DontDestroyOnLoad(m_Instance);
    }

    public IObservable<Unit> FadeOutAsync(float delay = 0)
    {
        return Observable.Defer(() =>
        {
            gameObject.SetActive(true);
            SetRandomMaskSprite();
            m_Animator.Play("out");

            float length = 1 + delay;
            return Observable.Timer(TimeSpan.FromSeconds(length)).AsUnitObservable();
        });
    }

    public void FadeInImmediate()
    {
        gameObject.SetActive(false);
    }
    
    public IObservable<Unit> FadeInAsync()
    {
        return Observable.Defer(() =>
        {
            gameObject.SetActive(true);
            m_Animator.Play("in");
            SetRandomMaskSprite();

            const float length = 1f;
            return Observable.Timer(TimeSpan.FromSeconds(length))
                .Do(_ => gameObject.SetActive(false))
                .AsUnitObservable();
        });
    }

    private void SetRandomMaskSprite()
    {
        var index = Random.Range(0, m_MaskSprites.Length);
        m_MaskImage.sprite = m_MaskSprites[index];
    }
}
