using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class MusicMasterData : ScriptableObject
{
    public MusicContext[] contextList;

    private static MusicMasterData m_Instance;

    public static MusicMasterData Instance
    {
        get
        {
            if (m_Instance == null)
            {
                m_Instance = Resources.Load <MusicMasterData> ("music_master_data");
            }

            return m_Instance;
        }
        set =>m_Instance = value;
    }
}