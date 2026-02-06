using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class UiResult : MonoBehaviour
{
	[SerializeField]
	private Button m_BackButton = default;

	public Button BackButton => m_BackButton;

	[SerializeField]
	private ResultScore m_ResultScore = default;

	public int Score
	{
		set => m_ResultScore.Score = value;
	}

	public bool HighScore
	{
		set => m_ResultScore.IsHighScore = value;
	}

	public bool FullCombo
	{
		set => m_ResultScore.IsFullCombo = value;
	}
}