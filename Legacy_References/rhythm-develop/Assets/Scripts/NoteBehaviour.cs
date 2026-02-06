using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class NoteBehaviour : MonoBehaviour
{
	[SerializeField]
	private Image m_Image = default;

	[SerializeField]
	private Sprite[] m_Sprites = default;

	[SerializeField]
	private Vector3 m_TargetPosition = default;

	private float m_Bpm;
	
	private float Speed => m_Bpm * 7f * m_SpeedRate;
	private float m_SpeedRate = 1.0f;

	public void Setup( Note note, ScoreManager scoreManager, float bpm, float speedRate )
	{
		m_Bpm = bpm;
		m_SpeedRate = speedRate;
		
		scoreManager.EvolutionLevel
		.Subscribe( x =>
		{
			m_Image.sprite = m_Sprites[Mathf.Min( x, m_Sprites.Length - 1 )];
		} )
		.AddTo( this );

		var rad = note.Angle * Mathf.Deg2Rad;
		var direction = new Vector3( Mathf.Sin( rad ), Mathf.Cos( rad ), 0 );
		note.RemainingTime
		.Subscribe( x =>
		{
			transform.localPosition = m_TargetPosition - direction * ( x * Speed - 1 );
		} )
		.AddTo( this );

		transform.localRotation = Quaternion.Euler( 0, 0, -note.Angle );

		note.OnSucceed
		.Subscribe( _ =>
		{
			Destroy( gameObject );
		} )
		.AddTo( this );

		note.OnFailed
		.Subscribe( _ =>
		{
			Destroy( gameObject );
		} )
		.AddTo( this );
	}
}
