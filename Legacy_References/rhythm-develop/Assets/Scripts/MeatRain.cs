using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Random = UnityEngine.Random;

public class MeatRain : MonoBehaviour
{
	[SerializeField]
	private Meat m_MeatSrc = default;

	[SerializeField]
	private float m_MinInterval = 0.5f;
	[SerializeField]
	private float m_MaxInterval = 0.7f;

	[SerializeField]
	private float m_MinScale = 0.7f;

	[SerializeField]
	private float m_MaxScale = 1.0f;

	[SerializeField]
	private float m_MinSpeed = 30f;

	[SerializeField]
	private float m_MaxSpeed = 40f;

	private RectTransform m_RectTransform;

	private readonly CompositeDisposable m_ActiveDisposables = new CompositeDisposable();

	private List<GameObject> m_MeatList = new List<GameObject>();

	private void OnEnable()
	{
		m_RectTransform = ( RectTransform ) transform;

		CreateMeats();
	}

	private void OnDisable()
	{
		foreach( var meat in m_MeatList )
		{
			Destroy( meat );
		}

		m_MeatList.Clear();
		m_ActiveDisposables.Clear();
	}

	private void CreateMeats()
	{
		var num = Random.Range( 3, 6 );

		for( var i = 0; i < num; i++ )
		{
			CreateMeat(DataManager.Instance.EvolutionRank);
		}

		Observable.Timer( TimeSpan.FromSeconds( Random.Range( m_MinInterval, m_MaxInterval ) ) )
		.Subscribe( _ =>
		{
			CreateMeats();
		} )
		.AddTo( m_ActiveDisposables )
		.AddTo( this );
	}

	private void CreateMeat(int level)
	{
		var meat = Instantiate( m_MeatSrc, transform, true );
		meat.Level = Random.Range(0, Mathf.Min(level + 1, Definition.MAX_LEVEL));
		meat.gameObject.SetActive( true );
		var meatRect = ( RectTransform )meat.transform;

		var rect = m_RectTransform.rect;
		var x = Random.Range( -rect.width / 2, rect.width / 2 );
		meatRect.anchoredPosition = new Vector2( x, 0 );

		var speed = Random.Range( m_MinSpeed, m_MaxSpeed );
		var angle = Random.Range( -45, 45 );

		meatRect.rotation = Quaternion.Euler( 0, 0, angle );

		meatRect.transform.localScale = Vector3.one * Random.Range( m_MinScale, m_MaxScale );

		m_MeatList.Add( meat.gameObject );

		Observable.EveryUpdate()
		.Subscribe( _ =>
		{
			meatRect.transform.position += Vector3.down * ( speed * Time.deltaTime );
		} )
		.AddTo( m_ActiveDisposables )
		.AddTo( meat );

		Observable.Timer( TimeSpan.FromSeconds( 3f ) )
		.Subscribe( _ => Destroy( meat.gameObject ) )
		.AddTo( meat );
	}
}