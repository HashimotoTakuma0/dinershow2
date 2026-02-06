using System;
using UniRx;
using UnityEngine;

public class OrientationController : MonoBehaviour
{
    private void Start()
    {
        InputManager.CurrentAngle
            .Subscribe(x => { transform.localRotation = Quaternion.Euler(0, 0, -x); })
            .AddTo(this);
    }
}
