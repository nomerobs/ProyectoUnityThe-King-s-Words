using UnityEngine;

public class MenuFunctions : MonoBehaviour
{
    private GameManager gameManager;
    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
    }
    public void Exit()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    public void Options()
    {

    }
    public void Cambio(string Escena)
    {
        Debug.Log(Escena);
    }
}
