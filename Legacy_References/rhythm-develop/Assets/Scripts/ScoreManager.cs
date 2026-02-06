using UniRx;
using UnityEngine;

public class ScoreManager
{
    private readonly FloatReactiveProperty m_CurrentScore = new FloatReactiveProperty();
    public IReadOnlyReactiveProperty<float> CurrentScore => m_CurrentScore;
    
    public readonly IntReactiveProperty m_EvolutionLevel = new IntReactiveProperty();
    public IReadOnlyReactiveProperty<int> EvolutionLevel => m_EvolutionLevel;
    
    private readonly CompositeDisposable m_Disposables = new CompositeDisposable();

    public int MaxCombo { get; private set; }

    private readonly IntReactiveProperty m_CurrentCombo = new IntReactiveProperty();
    public IReadOnlyReactiveProperty<int> CurrentCombo => m_CurrentCombo;
    
    public ScoreManager(MusicContext context, NotesController notesController)
    {
        notesController.OnMiss
            .Subscribe(_ => { m_CurrentCombo.Value = 0; })
            .AddTo(m_Disposables);
        
        context.GetMusicData(out _, out var notesData);
        var num = notesData.Count;

        notesController.OnSucceed
            .Subscribe(_ =>
            {
                m_CurrentCombo.Value++;
                MaxCombo = Mathf.Max(m_CurrentCombo.Value, MaxCombo);
                m_CurrentScore.Value += context.GetScore(m_CurrentCombo.Value, num);
                m_EvolutionLevel.Value = context.GetEvolutionRank(m_CurrentScore.Value);
            })
            .AddTo(m_Disposables);
    }

    public void Dispose()
    {
        m_Disposables.Clear();
    }
}
