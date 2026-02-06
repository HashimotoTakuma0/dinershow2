using System;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleSceneObject : MonoBehaviour
{
    private const float LOAD_DELAY = 0.5f;
    
    [SerializeField] 
    private Button m_StartButton = default;

    [SerializeField] 
    private GameObject m_ScreenCollider = default;

    [SerializeField] private Button m_InformationButton;

    [SerializeField] 
    private AudioSource m_BgmAudioSource = default;

    [SerializeField] private Animator m_TitleFadeAnimator = default;

    [SerializeField] private UiLevelSelect m_UiLevelSelect;

    [SerializeField] private Button m_HiddenButton = default;
    
    private int m_HiddenButtonTapCount;
    
    private enum State
    {
        Active,
        LoadNextScene,
    }

    private State m_State = State.Active;

    // Start is called before the first frame update
    void Start()
    {
        m_ScreenCollider.SetActive(false);
        FadeController.Load();
        m_TitleFadeAnimator.enabled = false;

        m_StartButton.OnClickAsObservable()
            .SelectMany(_ =>
            {
                if (UserData.IsReleasedHardMode)
                {
                    m_StartButton.gameObject.SetActive(false);
                    m_UiLevelSelect.gameObject.SetActive(true);
                    m_UiLevelSelect.Interactable = true;
                    return Observable.ReturnUnit();
                }

                return StepSceneAsync(Definition.Difficulty.Normal);
            })
            .Subscribe()
            .AddTo(this);
                
        m_UiLevelSelect.gameObject.SetActive(false);
        
        m_UiLevelSelect.OnSelect
            .Do(difficulty =>
            {
                m_UiLevelSelect.Interactable = false;
            })
            .SelectMany(StepSceneAsync)
            .Subscribe()
            .AddTo(this);

        m_HiddenButton.OnClickAsObservable()
            .Subscribe(_ =>
            {
                m_HiddenButtonTapCount++;
                if (m_HiddenButtonTapCount >= 5)
                {
                    UserData.IsForceReleasedHardMode = true;
                }
            })
            .AddTo(this);
        
        m_InformationButton.OnClickAsObservable()
            .Subscribe(_ =>
            {
                SceneManager.LoadScene("license");
            })
            .AddTo(this);
    }

    private void Update()
    {
        switch (m_State)
        {
            case State.LoadNextScene:
                m_BgmAudioSource.volume -= Time.deltaTime / LOAD_DELAY;
                break;
        }
    }

    private IObservable<Unit> StepSceneAsync(Definition.Difficulty difficulty)
    {
        return Observable.Defer(() =>
        {
            DataManager.Instance.Difficulty = difficulty;
            m_State = State.LoadNextScene;
            
            var fadeStream = Observable.Defer(() =>
            {
                m_TitleFadeAnimator.enabled = true;
                return Observable.Timer(TimeSpan.FromSeconds(1.5f))
                    .AsUnitObservable();
            });
            var loadStream = Resources.LoadAsync("music_master_data").AsObservable().AsUnitObservable();

            return Observable.WhenAll(fadeStream, loadStream)
                .SelectMany(_ =>
                {
                    m_ScreenCollider.SetActive(true);
                    return SceneManager.LoadSceneAsync("select").AsAsyncOperationObservable();
                })
                .AsSingleUnitObservable();
        });
    }
}
