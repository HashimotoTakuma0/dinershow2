using System;
using UnityEngine;
using UnityEngine.UI;

public class ResultDinosaur : MonoBehaviour
{
    [SerializeField] 
    private Animator m_Animator = default;

    [SerializeField] 
    private int m_Level;

    [SerializeField] 
    private int m_State = 1;

    private int m_CurrentState = 0;


    public int Level
    {
        set => m_Level = value;
        get => m_Level;
    }

    private void Start()
    {
        Level = DataManager.Instance.EvolutionRank;
    }

    private void LateUpdate()
    {
        if (m_State != m_CurrentState)
        {
            ChangeState(m_State);
        }
    }

    private void ChangeState(int state)
    {
        m_Animator.Play($"result_dinosaur_{Level}_{state:00}");
        m_CurrentState = state;
    }
}
