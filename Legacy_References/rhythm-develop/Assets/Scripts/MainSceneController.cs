using System;
using MoreMountains.NiceVibrations;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainSceneController : MonoBehaviour
{
	private enum State
	{
		Setup,
		Playing,
		Finish,
	}

	[SerializeField] private NoteBehaviour m_NoteBehaviourPrefab = default;
	[SerializeField] private Button m_ExitButton = default;
	[SerializeField] private AudioSource m_AudioSource = default;
	[SerializeField] private AudioSource m_DonAudioSource = default;
	[SerializeField] private Transform m_NotesRoot = default;
	[SerializeField] private Dinosaur m_Dinosaur = default;
	[SerializeField] private ScoreBoard m_ScoreBoard = default;
	[SerializeField] private ScoreBoard m_ComboBoard = default;
	[SerializeField] private GameObject[] m_LineEffects;

	private NotesController m_NotesController;
	private ScoreManager m_ScoreManager;
	private State m_State;
	private readonly FloatReactiveProperty m_TimeScale = new FloatReactiveProperty( 1.0f );
	private int m_TapCount = 0;

	// Start is called before the first frame update
	private void Start()
	{
		var musicContext = DataManager.Instance.MusicContext;

		musicContext.GetMusicData( out var bpm, out var notesData );

		m_Dinosaur.Setup( bpm );

		m_NotesController = new NotesController();
		m_ScoreManager = new ScoreManager( musicContext, m_NotesController );
		m_NotesController.Setup( notesData, bpm, m_NoteBehaviourPrefab, musicContext.notesSpeed, m_NotesRoot, m_ScoreManager );

		m_ScoreManager.CurrentScore
		.Subscribe( x => m_ScoreBoard.Score =Mathf.RoundToInt(x) )
		.AddTo( this );

		m_ScoreManager.CurrentCombo
		.Subscribe( x => m_ComboBoard.Score = x )
		.AddTo( this );

		m_ScoreManager.EvolutionLevel
		.Skip( 1 )
		.Subscribe( x => m_Dinosaur.Evolve( x ) )
		.AddTo( this );

		m_NotesController.OnSucceed
		.Subscribe( x =>
		{
			MMVibrationManager.Haptic( HapticTypes.HeavyImpact );
			m_Dinosaur.Succeed( x.Item2 );

			var lineEffect = m_LineEffects[x.Item1];
			lineEffect.SetActive( true );
			var duration = Mathf.Min( x.Item2 - 0.05f, 1 / 30f );
			Observable.Timer( TimeSpan.FromSeconds( duration ) )
			.Subscribe( _ =>
			{
				lineEffect.SetActive( false );
			} )
			.AddTo( this );
		} )
		.AddTo( this );

		m_NotesController.OnMiss
		.Subscribe( x =>
		{
			Handheld.Vibrate();
			m_Dinosaur.Miss( x );
		} )
		.AddTo( this );

		m_ExitButton.OnClickAsObservable()
		.Subscribe( _ =>
		{
			m_TapCount++;

			if( m_TapCount >= 3 )
			{
				SceneManager.LoadScene( "title" );
			}
		} )
		.AddTo( this );

		m_AudioSource.clip = musicContext.musicData.audioClip;
		m_AudioSource.Stop();

		m_State = State.Setup;

		const float delay = 3f;

		var setupStream = Observable.WhenAll( Observable.Timer( TimeSpan.FromSeconds( delay ) ).AsUnitObservable(), FadeController.Instance.FadeInAsync() )
		                  .AsSingleUnitObservable()
		                  .Do( _ =>
		{
			m_AudioSource.Play();
		} )
		.AsUnitObservable();

		Observable.TimerFrame( 1 )
		.Subscribe( _ => { m_State = State.Playing; } );

		var playingStream = Observable.Timer( TimeSpan.FromSeconds( musicContext.musicData.audioClip.length + delay + 1f ) )
		                    .Do( _ =>
		{
			DataManager.Instance.Score = Mathf.RoundToInt(m_ScoreManager.CurrentScore.Value);
			m_State = State.Finish;
		} )
		.AsUnitObservable();

		var finishStream = FadeController.Instance.FadeOutAsync()
		                   .SelectMany( _ => SceneManager.LoadSceneAsync( "result" ).AsAsyncOperationObservable() )
		                   .AsUnitObservable();

		Observable.Concat( setupStream, playingStream, finishStream )
		.AsSingleUnitObservable()
		.Subscribe()
		.AddTo( this );

		m_TimeScale
		.Subscribe( x =>
		{
			Time.timeScale = x;
			m_AudioSource.pitch = x;
		} )
		.AddTo( this );
	}

	// Update is called once per frame
	private void Update()
	{
		if( Input.GetKeyUp( KeyCode.Q ) )
		{
			SceneManager.LoadScene( "select" );
		}

		if( Input.GetKeyUp( KeyCode.F ) )
		{
			if( m_TimeScale.Value >= 1.0f )
			{
				m_TimeScale.Value += 1;
			}
			else
			{
				m_TimeScale.Value += 0.25f;
			}
		}

		if( Input.GetKeyUp( KeyCode.S ) )
		{
			if( m_TimeScale.Value > 1.0f )
			{
				m_TimeScale.Value = Mathf.Max( 1, m_TimeScale.Value - 1 );
			}
			else
			{
				m_TimeScale.Value = Mathf.Max( m_TimeScale.Value - 0.25f, 0 );
			}
		}

		if( Input.GetKeyUp( KeyCode.P ) )
		{
			m_TimeScale.Value = 0;
		}

		if( m_State == State.Playing )
		{
			m_NotesController.Update( Time.deltaTime );
		}
	}

	private void OnDestroy()
	{
		m_NotesController.Dispose();
		m_ScoreManager.Dispose();
	}
}
