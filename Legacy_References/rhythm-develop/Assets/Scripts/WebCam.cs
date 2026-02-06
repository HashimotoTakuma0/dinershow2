using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UI;

public class WebCam : MonoBehaviour
{
	[SerializeField]
	private Image m_Image;

	private WebCamTexture m_WebCamTexture;
	private const int FPS = 60;

	private void Start()
	{
		var cameraMode = PlayerPrefs.GetInt( "CameraMode" );

		if( cameraMode == 0 )
		{
			gameObject.SetActive( false );
			return;
		}

		m_Image.transform.rotation *= Quaternion.Euler( 0, 0, 90 );
		var rect = ( RectTransform ) m_Image.transform;
		var size = rect.rect.size;
		rect.localScale = new Vector3( -size.y / size.x, size.x / size.y, 1 );

		var outCamera = WebCamTexture.devices[cameraMode - 1];
		m_WebCamTexture = new WebCamTexture( outCamera.name, Screen.width, Screen.height, FPS );

		m_WebCamTexture.Play();

		m_Image.material.mainTexture = m_WebCamTexture;
		m_Image.material.SetInt( "_Width", Screen.width );
		m_Image.material.SetInt( "_Height", Screen.height );
	}
}