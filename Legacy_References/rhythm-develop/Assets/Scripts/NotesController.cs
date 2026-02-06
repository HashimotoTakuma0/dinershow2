using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using Object = UnityEngine.Object;

public class NotesController
{
	private float m_ElapsedTime;
	private readonly List<Note> m_NotesList = new List<Note>();
	private NoteBehaviour m_NoteBehaviourPrefab;
	private readonly Dictionary<Note, NoteBehaviour> m_NotesBehaviourList = new Dictionary<Note, NoteBehaviour>();

	private readonly Subject<Tuple<int, float>> m_SucceedSubject = new Subject<Tuple<int, float>>();
	public IObservable<Tuple<int, float>> OnSucceed => m_SucceedSubject;

	private readonly Subject<float> m_MissSubject = new Subject<float>();
	public IObservable<float> OnMiss => m_MissSubject;

	private readonly CompositeDisposable m_Disposables = new CompositeDisposable();

	private readonly int[] ANGLES = {-Definition.Angle * 2, -Definition.Angle, 0, Definition.Angle, Definition.Angle * 2};
	public void Setup( Dictionary<float, int> music, float bpm, NoteBehaviour noteBehaviourPrefab, float speedRate, Transform notesRoot, ScoreManager scoreManager )
	{
		m_NoteBehaviourPrefab = noteBehaviourPrefab;

		foreach( var keyValue in music )
		{
			if( keyValue.Value == 0 )
			{
				continue;
			}

			var notes = new Note( keyValue.Key, ANGLES[keyValue.Value - 1] );

			notes.CurrentState
			.Subscribe( x =>
			{
				switch( x )
				{
					case Note.State.Active:
						var behaviour = Object.Instantiate( m_NoteBehaviourPrefab, notesRoot );
						behaviour.Setup( notes, scoreManager, bpm, speedRate );
						m_NotesBehaviourList.Add( notes, behaviour );
						break;

					case Note.State.Finished:
						if( m_NotesBehaviourList.TryGetValue( notes, out var result ) )
						{
							Object.Destroy( result.gameObject );
							m_NotesBehaviourList.Remove( notes );
						}

						break;
				}
			} )
			.AddTo( m_Disposables );

			var nextNotes = music.FirstOrDefault(x => x.Key > keyValue.Key && x.Value != 0);

			var nextNotesInterval = 1f;
			if(nextNotes.Value != 0)
			{
				nextNotesInterval = nextNotes.Key - keyValue.Key;
			}

			notes.OnSucceed
			.Subscribe( _ => m_SucceedSubject.OnNext( new Tuple<int, float>(notes.Angle / Definition.Angle+ 2, nextNotesInterval)  ) )
			.AddTo( m_Disposables );

			notes.OnFailed
			.Subscribe( _ => m_MissSubject.OnNext( nextNotesInterval ) )
			.AddTo( m_Disposables );

			m_NotesList.Add( notes );
		}
	}

	public void Update( float deltaTime )
	{
		m_ElapsedTime += deltaTime;

		if( m_NotesList.Count == 0 )
		{
			return;
		}
		
		foreach( var notes in m_NotesList )
		{
			notes.Update( m_ElapsedTime );
		}

		var currentNotes = m_NotesList[0];

		if( currentNotes.CurrentState.Value == Note.State.Finished )
		{
			m_NotesList.RemoveAt( 0 );
		}
	}

	public void Dispose()
	{
		m_Disposables.Clear();
	}
}
