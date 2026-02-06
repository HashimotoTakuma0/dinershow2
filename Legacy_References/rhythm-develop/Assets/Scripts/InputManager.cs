using System;
using UniRx;
using UnityEngine;


public class InputManager
{
	private static InputManager m_Instance;
	private static InputManager Instance
	{
		get
		{
			if( m_Instance == null )
			{
				m_Instance = new InputManager();
				Input.gyro.enabled = true;
				Observable.EveryUpdate()
				.Subscribe( _ => m_Instance.Update() );
			}

			return m_Instance;
		}
	}

	private readonly Vector3ReactiveProperty m_CurrentAttitude = new Vector3ReactiveProperty();
	public static IReadOnlyReactiveProperty<Vector3> CurrentAttitude => Instance.m_CurrentAttitude;

	private readonly FloatReactiveProperty m_CurrentAngle = new FloatReactiveProperty();
	public static IReadOnlyReactiveProperty<float> CurrentAngle => Instance.m_CurrentAngle;

	private const float SHAKE_ANGLE = 20f;

	private void Update()
	{
#if UNITY_EDITOR
		CheckKeyboard();
#elif UNITY_IOS || UNITY_ANDROID
		CheckAttitude();
#endif
	}

	private void CheckAttitude()
	{
		var attitude = Input.gyro.attitude;
		var rot = Quaternion.Euler( 90, 0, 0 ) * new Quaternion( -attitude.x, -attitude.y, attitude.z, attitude.w );

		var currentAttitude = rot ;
		var euler = currentAttitude.eulerAngles;

		for( var i = 0; i < 3; i++ )
		{
			if( euler[i] >= 180 )
			{
				euler[i] -= 360;
			}
		}

		m_CurrentAngle.Value = euler.z;
		m_CurrentAttitude.Value = currentAttitude.eulerAngles;
	}

	private void CheckKeyboard()
	{
		float speed = 320;

		if( Input.GetKey( KeyCode.LeftArrow ) )
		{
			speed *= -Time.deltaTime;
		}
		else if( Input.GetKey( KeyCode.RightArrow ) )
		{
			speed *= Time.deltaTime;
		}
		else
		{
			speed = 0;
		}

		m_CurrentAngle.Value += speed;
	}
}
