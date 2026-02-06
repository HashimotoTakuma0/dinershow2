using UnityEngine;

[CreateAssetMenu(menuName = "MusicData")]
public class MusicData : ScriptableObject
{
    public AudioClip audioClip;
    public int bpm = 120;
    public int beat = 4;
    public int unit = 4;
    public int[] notes;
}
