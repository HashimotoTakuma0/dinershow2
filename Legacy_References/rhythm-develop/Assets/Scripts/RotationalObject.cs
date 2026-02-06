using UniRx;
using UnityEngine;

public class RotationalObject : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var initialRot = transform.localRotation;
        InputManager.CurrentAngle
            .Subscribe(angle =>
            {
                transform.localRotation = Quaternion.Euler(0, 0, angle) * initialRot;
            })
            .AddTo(this);
    }
}
