using UniRx;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Vector3 m_BasePosition = Vector3.down * 3;

    // Start is called before the first frame update
    void Start()
    {
        InputManager.CurrentAngle
            .Subscribe(angle =>
            {
                transform.rotation = Quaternion.Euler(0, 0, angle);
                transform.position = m_BasePosition - transform.rotation * m_BasePosition + Vector3.back * 10;
            })
            .AddTo(this);
    }
}
