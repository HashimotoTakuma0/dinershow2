using System;
using UniRx;
using UnityEngine;

public class Note
{
	public enum State
	{
		Idle,
		Active,
		Finished,
	}

	private const float ACTIVE_TIME = 5;
	private const float BUFFER_TIME = 0.1f;
	private const float BEFORE_TIME = 0.03f;
	private const float SUCCESS_ANGLE_THRESHOLD = 24;

	public int Angle { get; }
	private readonly float m_CorrectTime;

	private readonly ReactiveProperty<State> m_CurrentState = new ReactiveProperty<State>();
	public IReadOnlyReactiveProperty<State> CurrentState => m_CurrentState;

	private readonly FloatReactiveProperty m_RemainingTime = new FloatReactiveProperty();
	public IReadOnlyReactiveProperty<float> RemainingTime => m_RemainingTime;

	private readonly Subject<Unit> m_SucceedSubject = new Subject<Unit>();
	public IObservable<Unit> OnSucceed => m_SucceedSubject;

	private readonly Subject<Unit> m_FailedSubject = new Subject<Unit>();
	public IObservable<Unit> OnFailed => m_FailedSubject;

	private bool m_IsSucceeded;

	public Note( float correctTime, int angle )
	{
		m_CorrectTime = correctTime;
		Angle = angle;
		m_CurrentState.Value = State.Idle;
	}

	public void Update( float currentTime )
	{
		m_RemainingTime.Value = currentTime - m_CorrectTime;

		switch( m_CurrentState.Value )
		{
			case State.Idle:
				if( currentTime >= m_CorrectTime - ACTIVE_TIME - BUFFER_TIME )
				{
					if( Mathf.Abs( InputManager.CurrentAngle.Value + Angle ) < SUCCESS_ANGLE_THRESHOLD )
					{
						m_IsSucceeded = true;
					}
				}

				if( currentTime >= m_CorrectTime - ACTIVE_TIME )
				{
					m_CurrentState.Value = State.Active;
				}

				break;

			case State.Active:
				if( currentTime >= m_CorrectTime - BEFORE_TIME )
				{
					if( m_IsSucceeded )
					{
						m_SucceedSubject.OnNext( Unit.Default );
						m_CurrentState.Value = State.Finished;
						break;
					}

					if( Mathf.Abs( InputManager.CurrentAngle.Value + Angle ) < SUCCESS_ANGLE_THRESHOLD )
					{
						m_SucceedSubject.OnNext( Unit.Default );
						m_CurrentState.Value = State.Finished;
					}
					else if( currentTime >= m_CorrectTime + BUFFER_TIME )
					{
						m_FailedSubject.OnNext( Unit.Default );
						m_CurrentState.Value = State.Finished;
					}
				}

				break;
		}
	}
}