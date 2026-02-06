using UnityEngine;
using UnityEngine.UI;

public class ResultScore : MonoBehaviour
{
	[SerializeField]
	private Image[] m_Images = default;

	[SerializeField]
	private Sprite[] m_Sprites = default;

	[SerializeField]
	private Image m_HighScoreImage = default;

	[SerializeField]
	private Image m_FullComboImage = default;

	public int Score
	{
		set
		{
			var score = value;

			foreach( var image in m_Images )
			{
				image.sprite = m_Sprites[score % 10];
				score /= 10;
			}
		}
	}

	public bool IsHighScore
	{
		set => m_HighScoreImage.enabled = value;
	}

	public bool IsFullCombo
	{
		set
		{
			m_FullComboImage.enabled = value;

			if( value )
			{
				m_HighScoreImage.enabled = false;
			}
		}
	}
}