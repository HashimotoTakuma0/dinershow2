using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	// Start is called before the first frame update
	void Start()
	{
		DontDestroyOnLoad( this );
		SceneManager.LoadScene( "title" );
	}
}
