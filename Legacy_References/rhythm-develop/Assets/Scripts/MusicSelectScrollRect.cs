using System;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class MusicSelectScrollRect : MonoBehaviour
{
	[SerializeField]
	private Vector2 m_ElementPositionOffset = new Vector2(0, -340);
	
	[SerializeField]
	private ScrollRect m_ScrollRect = default;

	[SerializeField]
	private MusicSelectElement m_MusicSelectElement = default;

	[SerializeField]
	private GameObject m_ScreenCollider = default; //タップ済みかどうか判別するためのもの

	[SerializeField]
	private GameObject m_Content = default;

	[SerializeField]
	private float m_ContentBottomOffset;

	private MusicSelectElement m_Selected; //選択されているエレメント

	private readonly List<MusicSelectElement> m_ElementList = new List<MusicSelectElement>(); //生成されたエレメントのリスト

	private Subject<Unit> m_SelectedSubject = new Subject<Unit>();
	public IObservable<Unit> OnSelected => m_SelectedSubject;
	
	// Start is called before the first frame update
	private void Start()
	{
		m_ScreenCollider.SetActive( false );

		var masterData = MusicMasterData.Instance;

		var contexts = masterData.contextList.Where(x => x.difficulty == DataManager.Instance.Difficulty).ToArray();
		var list = contexts.ToList();
		list.Sort((a, b) => a.level - b.level);
		for( var i = 0; i < list.Count; i++ )
		{
			var context = list[i];

			MusicSelectElement selectElement;

			if( i == 0 )
			{
				selectElement = m_MusicSelectElement;
			}
			else
			{
				selectElement = Instantiate( m_MusicSelectElement, m_ScrollRect.content, true );
				var rectTransform = ( RectTransform ) selectElement.transform;
				rectTransform.anchoredPosition += Vector2.down * ( rectTransform.sizeDelta.y * i );
			}

			m_ElementList.Add( selectElement );

			selectElement.SetHighScore(UserData.GetHighScore(context.id));

			selectElement.SetContext( context );
			selectElement.InitializeValues();

			selectElement.Button.OnClickAsObservable()
			.Subscribe( _ =>
			{
				if( selectElement.State == MusicSelectElement.ELEMENT_STATE.CLOSE )
				{
					selectElement.OpenWindow();
					AudioSource audioSource;

					if( m_Selected != null )
					{
						m_Selected.CloseWindow();

						audioSource = m_Selected.GetComponent<AudioSource>();

						if( audioSource != null )
						{
							audioSource.Stop();
						}

					}

					m_Selected = selectElement;

					audioSource = m_Selected.GetComponent<AudioSource>();

					if( audioSource != null )
					{
						audioSource.Play();
					}

				}
				else
				{
					DataManager.Instance.MusicContext = context;
					m_SelectedSubject.OnNext(Unit.Default);
					m_ScreenCollider.SetActive( true );
				}
			} )
			.AddTo( this );
		}
	}

	// Update is called once per frame
	private void LateUpdate()
	{
		var length = 0f;
		var safeArea = Screen.safeArea.position;

		foreach (var selectElement in m_ElementList)
		{
			var rectTransform = ( RectTransform )selectElement.transform;
			rectTransform.anchoredPosition = Vector2.down * length + m_ElementPositionOffset - safeArea;
			length += rectTransform.sizeDelta.y;
		}
		length += m_ContentBottomOffset;
		var contentRectTransform = (RectTransform)m_Content.transform;
		contentRectTransform.sizeDelta = new Vector2( contentRectTransform.sizeDelta.x, length + 20f - m_ElementPositionOffset.y + safeArea.y );
	}
}
