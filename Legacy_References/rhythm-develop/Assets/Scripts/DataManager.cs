public class DataManager : Singleton<DataManager>
{
    public Definition.Difficulty Difficulty
    {
        get;
        set;
    }
    
    private MusicContext m_MusicContext;
    public MusicContext MusicContext 
    {
        get
        {
            if (m_MusicContext == null)
            {
                m_MusicContext = MusicMasterData.Instance.contextList[0];
            }

            return m_MusicContext;
        }
        set => m_MusicContext = value;
    }

    public int Score { get; set; } = 0;

    public int EvolutionRank => MusicContext.GetEvolutionRank(Score);
}