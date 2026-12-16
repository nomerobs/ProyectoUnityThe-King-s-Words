using UnityEngine;

public class nodestroy : MonoBehaviour
{
    public static nodestroy Instance;
    private void Awake()
    {
        // Evitar duplicados
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
