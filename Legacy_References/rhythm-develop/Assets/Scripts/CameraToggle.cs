using System;
using System.Collections;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class CameraToggle : MonoBehaviour
{
    [SerializeField] private Button m_Button = default;
    [SerializeField] private Image m_Image = default;
    [SerializeField] private Sprite m_OffImage = default;
    [SerializeField] private Sprite m_OutImage = default;
    [SerializeField] private Sprite m_InImage = default;

    private Definition.CameraMode m_CameraMode;
    
    // Start is called before the first frame update
    void Start()
    {
        var cameraMode = (Definition.CameraMode) PlayerPrefs.GetInt("CameraMode");

        StartCoroutine(UpdateCameraModeAsync(cameraMode));

        m_Button.OnClickAsObservable()
            .Subscribe(_ =>
            {
                StartCoroutine(UpdateCameraModeAsync((Definition.CameraMode)((int)(m_CameraMode+1) % 3)));
            })
            .AddTo(m_Button);
    }

    private IEnumerator UpdateCameraModeAsync(Definition.CameraMode cameraMode)
    {
        if (cameraMode == Definition.CameraMode.In || cameraMode == Definition.CameraMode.Out)
        {
            if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
            {
                yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
            }
        }
        
        if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            yield return null;
        }

        switch (cameraMode)
        {
            case Definition.CameraMode.Off:
                m_Image.sprite = m_OffImage;
                break;
            case Definition.CameraMode.Out:
                m_Image.sprite = m_OutImage;
                break;
            case Definition.CameraMode.In:
                m_Image.sprite = m_InImage;
                break;
        }

        m_CameraMode = cameraMode;
        
        PlayerPrefs.SetInt("CameraMode", (int)m_CameraMode);

        yield return null;
    }
}
