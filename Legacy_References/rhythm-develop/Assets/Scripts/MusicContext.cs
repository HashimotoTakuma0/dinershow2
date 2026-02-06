using System;

[Serializable]
public class MusicContext
{
	public string title;
	public int id;
	public Definition.Difficulty difficulty;
	public MusicData musicData;
	public int level;
	public float notesSpeed;
}