using System;
using UniRx;
using UnityEngine;

public class AnimationEffect : MonoBehaviour
{
    [SerializeField] 
    private Animator m_Animator = default;
    // Start is called before the first frame update
    void Start()
    {
        var length = m_Animator.GetCurrentAnimatorStateInfo(0).length;
        Observable.Timer(TimeSpan.FromSeconds(length))
            .Subscribe(_ => Destroy(gameObject))
            .AddTo(this);
    }
}
