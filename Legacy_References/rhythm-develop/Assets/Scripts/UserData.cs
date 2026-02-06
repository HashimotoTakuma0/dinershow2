using System.Linq;
using UnityEngine;

public class UserData
{
    private const string HIGH_SCORE = "HighScore";
    
    public static int GetHighScore(int id)
    {
        var key = GetHighScoreKey(id);
        if (PlayerPrefs.HasKey(key))
        {
            return PlayerPrefs.GetInt(key);
        }

        return 0;
    }

    public static void SaveHighScore(int id, int score)
    {
        PlayerPrefs.SetInt(GetHighScoreKey(id), score);
        PlayerPrefs.Save();
    }

    private static string GetHighScoreKey(int id)
    {
        return $"{HIGH_SCORE}[{id}]";
    }

    public static bool IsReleasedHardMode
    {
        get
        {
            if (IsForceReleasedHardMode)
            {
                return true;
            }

            var contexts =
                MusicMasterData.Instance.contextList.Where(x => x.difficulty == Definition.Difficulty.Normal);

            var count = 0;

            foreach (var context in contexts)
            {
                var score = GetHighScore(context.id);
                if (context.GetEvolutionRank(score) >= 2)
                {
                    count++;
                }
            }

            return count >= 5;
        }
    }

    public static bool IsForceReleasedHardMode
    {
        get => PlayerPrefs.GetInt("ForceReleasesHardMode") >= 1;
        set
        {
            PlayerPrefs.SetInt("ForceReleasesHardMode", value ? 1 : 0);
            PlayerPrefs.Save();  
        }
    }
}