using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class Dinosaur : MonoBehaviour
{
	[Serializable]
	private class EvolutionInfo
	{
		public Sprite headSprite;
		public Sprite bodySprite;
		public Sprite closeSprite;
		public Sprite damageSprite;
	}

	[SerializeField] private EvolutionInfo[] m_EvolutionInfos = default;

	[SerializeField]
	private GameObject m_SuccessEffectPrefab = default;

	[SerializeField]
	private Vector3 m_SuccessEffectPosition = default;

	[SerializeField]
	private Vector3 m_SuccessEffectRotation = default;

	[SerializeField]
	private GameObject m_GoodEffectPrefab = default;

	[SerializeField]
	private GameObject m_MissEffectPrefab = default;

	[SerializeField]
	private Vector3 m_GoodEffectPosition = default;

	[SerializeField]
	private Animator m_Animator = default;

	[SerializeField]
	private Transform m_RootTransform = default;

	[SerializeField]
	private Transform m_HeadTransform = default;

	[SerializeField]
	private Image m_HeadImage = default;

	[SerializeField]
	private Image m_BodyImage = default;

	[SerializeField]
	private Transform m_Option = default;

	[SerializeField] 
	private GameObject m_EvolutionEffectPrefab = default;

	private bool m_IsLookLeft = true;

	private float m_Bpm;
	private int m_EvolutionLevel;

	private readonly CompositeDisposable m_AnimationDisposables = new CompositeDisposable();

	private int EvolutionLevel
	{
		set
		{
			m_EvolutionLevel = value;
			var info = m_EvolutionInfos[value];
			m_HeadImage.sprite = info.headSprite;
			m_BodyImage.sprite = info.bodySprite;
			m_Option.gameObject.SetActive( value == 3 );
		}
	}

	private void Start()
	{
		EvolutionLevel = 0;
		InputManager.CurrentAngle
		.Subscribe( SetAngle )
		.AddTo( this );
	}

	public void Setup( float bpm )
	{
		m_Bpm = bpm;
		m_Animator.speed = 1 / ( 60 / bpm );
	}

	public void Succeed(float nextNotesInterval)
	{
		var effect = Instantiate( m_SuccessEffectPrefab, m_HeadTransform );
		var pos = m_SuccessEffectPosition;
		const float RANDOM_POSITION_X = 10;
		const float RANDOM_POSITION_Y = 10;
		pos.x += UnityEngine.Random.Range(-RANDOM_POSITION_X, RANDOM_POSITION_X);
		pos.y += UnityEngine.Random.Range(0, RANDOM_POSITION_Y);
		effect.transform.localPosition = pos;
		const float RANDOM_ROTATION = 0;
		var rot = m_SuccessEffectRotation;
		rot.z += UnityEngine.Random.Range(-RANDOM_ROTATION, RANDOM_ROTATION);
		effect.transform.localRotation = Quaternion.Euler(rot);

		var effect2 = Instantiate( m_GoodEffectPrefab, transform );
		effect2.transform.localPosition = m_GoodEffectPosition;

		m_HeadImage.sprite = m_EvolutionInfos[m_EvolutionLevel].closeSprite;
		var delay = Mathf.Min(nextNotesInterval - 0.05f, 60f / m_Bpm / 3);
		SetDefaultAnimationAsync(delay);
	}

	public void Miss(float nextNotesInterval)
	{
		m_Animator.Play( "Failed", 0, 0 );
		m_HeadImage.sprite = m_EvolutionInfos[m_EvolutionLevel].damageSprite;
		var delay = Mathf.Min(nextNotesInterval, 60f / m_Bpm / 3);
		SetDefaultAnimationAsync(delay);

		var effect = Instantiate( m_MissEffectPrefab, transform );
		effect.transform.localPosition = m_GoodEffectPosition;
	}

	private void SetDefaultAnimationAsync(float delay)
	{
		m_AnimationDisposables.Clear();

		Observable.Timer( TimeSpan.FromSeconds( delay ) )
		.Subscribe( _ =>
		{
			m_HeadImage.sprite = m_EvolutionInfos[m_EvolutionLevel].headSprite;
		} )
		.AddTo( m_AnimationDisposables );
	}

	private void SetAngle( float angle )
	{
		if( m_IsLookLeft && angle < -20 )
		{
			m_IsLookLeft = false;
			m_RootTransform.localScale = new Vector3( -1, 1, 1 );
		}
		else if( !m_IsLookLeft && angle > 20 )
		{
			m_IsLookLeft = true;
			m_RootTransform.localScale = new Vector3( 1, 1, 1 );
		}

		if( !m_IsLookLeft )
		{
			angle *= -1;
		}

		angle -= 30;

		m_HeadTransform.transform.localRotation = Quaternion.Euler( 0, 0, angle );
	}

	public void Evolve(int level)
	{
		var effect = Instantiate(m_EvolutionEffectPrefab, transform);
		Observable.Timer(TimeSpan.FromSeconds(0.5f))
			.Subscribe(_ => { Destroy(effect); })
			.AddTo(effect);
		EvolutionLevel = level;
	}
}
