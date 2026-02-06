using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class UiToggleButton : MonoBehaviour
{
    [SerializeField] 
    private Button m_Button = default;

    [SerializeField] private Image m_ToggleImage = default;

    [SerializeField] private Sprite m_OnSprite = default;
    [SerializeField] private Sprite m_OffSprite = default;
    
    private readonly BoolReactiveProperty m_IsOn = new BoolReactiveProperty();

    public IReadOnlyReactiveProperty<bool> IsOn => m_IsOn;

    public void SetOn(bool value)
    {
        m_IsOn.Value = value;
        m_ToggleImage.sprite = value ? m_OnSprite : m_OffSprite;
    }

    private void Awake()
    {
        m_Button.OnClickAsObservable()
            .Subscribe(_ => { SetOn(!m_IsOn.Value); })
            .AddTo(this);
    }
}