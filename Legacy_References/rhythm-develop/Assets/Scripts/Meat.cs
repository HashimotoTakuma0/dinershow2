using UnityEngine;
using UnityEngine.UI;

public class Meat : MonoBehaviour
{
	[SerializeField]
	private Image m_Image = default;

	[SerializeField]
	private Sprite[] m_Sprites = default;

	public int Level
	{
		set => m_Image.sprite = m_Sprites[value];
	}
}
