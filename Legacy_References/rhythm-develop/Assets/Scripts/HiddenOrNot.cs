using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ミュージックセレクト画面において、ウィンドウが閉じたときに表示されるかされないかの情報を保持するためのコンポーネントクラスです。
/// </summary>
public class HiddenOrNot : MonoBehaviour
{
    [SerializeField]
    private bool m_IsHidden; //閉じているときに隠すならtrue

    public bool IsHidden
    {
        get
        {
            return m_IsHidden;
        }
    }
}