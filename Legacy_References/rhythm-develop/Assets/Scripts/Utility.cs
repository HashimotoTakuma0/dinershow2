using System.Collections.Generic;
using UnityEngine;

public static class Utility
{
    public static void GetMusicData(
        this MusicContext context,
        out float bpm,
        out Dictionary<float, int> notesData)
    {
        notesData = new Dictionary<float, int>();
        bpm = context.musicData.bpm;

        const float delay = 3;

        for (var i = 0; i < context.musicData.notes.Length; i++)
        {
            if (context.musicData.notes[i] == 0)
            {
                continue;
            }
            
            notesData.Add( i * 60f / context.musicData.unit / context.musicData.bpm + delay, context.musicData.notes[i] );
        }
    }

    public static int GetMaxScore(this MusicContext context)
    {
        return context.level * 10000;
    }
    
    private static int GetRawMaxScore(this MusicContext context)
    {
        context.GetMusicData(out _, out var notesData);
        var num = notesData.Count;
        
        var maxScore = 0f;
        for (var i = 0; i < num; i++)
        {
            maxScore += GetRawScore(i + 1, num);
        }

        return (int)maxScore;
    }
    
    private static float GetRawScore(int combo, int numNotes)
    {
        return 100 + 100 * combo / (float)numNotes ;
    }

    public static float GetScore(this MusicContext context, int combo, int numNotes)
    {
        return GetRawScore(combo, numNotes) * context.GetMaxScore() / context.GetRawMaxScore();
    }

    public static int GetEvolutionRank(this MusicContext context, float score)
    {
        var rate = Mathf.RoundToInt(score) * 100 / context.GetMaxScore();

        for (var i = 0; i < Definition.RANK_UP_SCORE_RATE.Length; i++)
        {
            var rankUpRate = Definition.RANK_UP_SCORE_RATE[i];
            if (rate < rankUpRate)
            {
                return i;
            }
        }

        return Definition.RANK_UP_SCORE_RATE.Length;
    }
}
