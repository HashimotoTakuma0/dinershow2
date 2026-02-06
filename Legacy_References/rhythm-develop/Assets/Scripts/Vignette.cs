using UnityEngine;

public class Vignette : MonoBehaviour
{
    private static Vignette m_Instance;
    
    // Start is called before the first frame update
    private void Start()
    {
        if (m_Instance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }
        
        DontDestroyOnLoad(this);     
        transform.SetSiblingIndex(1000);
        m_Instance = this;
    }
}
