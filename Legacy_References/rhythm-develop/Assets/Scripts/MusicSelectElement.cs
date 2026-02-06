using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class MusicSelectElement : MonoBehaviour
{
	[SerializeField]
	private float m_OpendHeight;

	[SerializeField]
	private TMP_Text m_TitleText = default;

	[SerializeField]
	private Button m_Button = default;

	[SerializeField]
	private GameObject m_HighScoreObject = default;

	[SerializeField]
	private TMP_Text m_HighScoreText = default;

	[SerializeField]
	private GameObject m_LevelImage = default;

	[SerializeField]
	private Image m_FaceImage = default;

	[SerializeField]
	private List<Sprite> m_FaceImages = default;

	[SerializeField]
	private Sprite m_Ammonite = default;

	private int m_Level;
	private int m_HighScore;
	private int m_EvolutionRank;
	private float m_OpenDef; //開いたときと閉じたときとのウィンドウのサイズの差
	private float m_ClosedWindowHeight;

	public enum ELEMENT_STATE
	{
		CLOSE = 0, //閉じた状態
		OPEN = 1, //開かれた状態
	}

	private ELEMENT_STATE m_State;

	public Button Button => m_Button;
	public ELEMENT_STATE State => m_State;

	private void Start()
	{
		GetComponentInChildren<SeButton>().enabled = false;
	}

	public void SetHighScore( int highScore )
    {
		m_HighScore = highScore;
    }

	public void SetContext( MusicContext context )
	{
		m_State = ELEMENT_STATE.CLOSE;
		m_TitleText.text = context.title;

		m_HighScoreText.text = m_HighScore.ToString();

		//閉じたときに隠すかどうかの判定
		JudgeHiddenOrNot(m_HighScoreObject, ELEMENT_STATE.CLOSE);

		m_Level = context.level;

		m_EvolutionRank = context.GetEvolutionRank( m_HighScore );
		m_FaceImage.sprite = m_FaceImages[m_EvolutionRank];

		//レベルに応じてアンモナイトの色を調整
		for( int i = 0; i < context.level; i++ )
		{
			m_LevelImage.transform.GetComponentsInChildren<Image>()[i].sprite = m_Ammonite;
		}

		//閉じたときに隠すかどうかの判定
		JudgeHiddenOrNot(m_LevelImage, ELEMENT_STATE.CLOSE);

		AudioSource audioSource = GetComponent<AudioSource>();

		if( audioSource != null )
		{
			audioSource.clip = context.musicData.audioClip;
		}
	}

	public void JudgeHiddenOrNot(GameObject gameObject, ELEMENT_STATE state)
    {
		HiddenOrNot hiddenOrNot;
		hiddenOrNot = gameObject.GetComponent<HiddenOrNot>();
		if (hiddenOrNot != null)
		{
            switch (state)
            {
				case ELEMENT_STATE.CLOSE:
					//閉じている時の状態にセット
					gameObject.SetActive(!hiddenOrNot.IsHidden);
					break;
				case ELEMENT_STATE.OPEN:
					//閉じているときに見えているものは開いているときも見えるので何もしない
					if(hiddenOrNot.IsHidden == true)
                    {
						gameObject.SetActive(hiddenOrNot.IsHidden);
					}
					break;
			}
		}
	}

	//必要な変数を初期化する
	public void InitializeValues()
    {
		RectTransform rectTransform = gameObject.transform as RectTransform;
		if(rectTransform != null)
        {
			m_ClosedWindowHeight = rectTransform.sizeDelta.y;
        }

		m_OpenDef = m_OpendHeight - m_ClosedWindowHeight;
	}

	public void OpenWindow()
	{
		RectTransform rectTransform = transform as RectTransform;
		StartCoroutine( ChangeWindowSize( rectTransform, 1f ) );
		m_State = ELEMENT_STATE.OPEN;
		GetComponentInChildren<SeButton>().enabled = true;
	}

	public void CloseWindow()
	{
		RectTransform rectTransform = transform as RectTransform;
		StartCoroutine( ChangeWindowSize( rectTransform, -1f ) );
		m_State = ELEMENT_STATE.CLOSE;
		GetComponentInChildren<SeButton>().enabled = false;
	}

	/// <summary>
    /// ウィンドウの開閉を担当する関数
    /// </summary>
    /// 
    /// <param name="rectTransform">ウィンドウのRectTransform</param>
    /// <param name="judge">閉じるか開くかを判定する値</param>
    /// <returns></returns>
	private IEnumerator ChangeWindowSize( RectTransform rectTransform, float judge )
	{
		float width = rectTransform.sizeDelta.x;
		float height = rectTransform.sizeDelta.y;
		float tempHeight = height;

		//閉じる時の処理
		if( judge == -1 )
		{
			JudgeHiddenOrNot(m_HighScoreObject, ELEMENT_STATE.CLOSE);
			JudgeHiddenOrNot(m_LevelImage, ELEMENT_STATE.CLOSE);
		}

		while( judge * tempHeight < judge * height + m_OpenDef )
		{
			tempHeight = tempHeight + judge * 80f;
			rectTransform.sizeDelta = new Vector2( width, tempHeight );
			yield return new WaitForSeconds( 0.08f );
		}

		yield return new WaitForSeconds( 0.08f );

		//開く時の処理
		if( judge == 1 )
		{
			JudgeHiddenOrNot(m_HighScoreObject, ELEMENT_STATE.OPEN);
			JudgeHiddenOrNot(m_LevelImage, ELEMENT_STATE.OPEN);
		}
	}
}
