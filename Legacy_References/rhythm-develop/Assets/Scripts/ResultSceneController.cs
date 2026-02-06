using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultSceneController : MonoBehaviour
{
    [SerializeField]
    private UiResult m_UiResult = default;

    // Start is called before the first frame update
    void Start()
    {
        var data = DataManager.Instance;
        m_UiResult.Score = data.Score;
        var musicId = DataManager.Instance.MusicContext.id;
        var highScore = UserData.GetHighScore( musicId );

        var isHighScore = data.Score > highScore;
        if( isHighScore )
        {
            UserData.SaveHighScore( musicId, data.Score );
        }

        m_UiResult.HighScore = isHighScore;
        var isFullCombo = DataManager.Instance.MusicContext.GetMaxScore() == data.Score;
        m_UiResult.FullCombo = isFullCombo;

        m_UiResult.BackButton.OnClickAsObservable()
            .SelectMany(FadeController.Instance.FadeOutAsync())
            .SelectMany( _ =>
            {
                return SceneManager.LoadSceneAsync( "select" ).AsAsyncOperationObservable();
            } )
            .Subscribe()
            .AddTo( this );

        FadeController.Instance.FadeInImmediate();
        m_UiResult.GetComponent<Animator>().Play( "ui_result" );
    }
}