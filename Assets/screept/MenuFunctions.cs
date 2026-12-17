using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuFunctions : MonoBehaviour
{
    private GameManager gameManager;
    public GameObject OptionsMenu;
    private void Awake()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }
    public void Exit()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    public void OptionsIn()
    {
        gameManager.Menu();
        OptionsMenu.SetActive(true);
    }
    public void OptionsOut()
    {
        gameManager.Menu();
        OptionsMenu.SetActive(false);
    }
    public void CreditsIn(GameObject credits)
    {
        gameManager.Menu();
        credits.SetActive(true);
    }
    public void CreditsOut(GameObject credits)
    {
        gameManager.Menu();
        credits.SetActive(false);
    }
    public void Cambio(string Escena)
    {
        Debug.Log(Escena);
        SceneManager.LoadScene(Escena);
        gameManager.GameMain();
    }
}
