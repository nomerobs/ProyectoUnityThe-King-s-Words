using UnityEngine;
using UnityEngine.SceneManagement;

public class LetterCatch : MonoBehaviour
{
    private InputSystem_Actions input;
    private GameManager manager;
    public GameObject MiniGame;
    private AudioManager audioManager;
    public string audio;
    public bool good;
    private void Awake()
    {
        manager = FindFirstObjectByType<GameManager>();
        audioManager = FindFirstObjectByType<AudioManager>();
        input = new InputSystem_Actions();
        input.Enable();
    }
    private void OnTriggerStay(Collider other)
    {
        if (input.Player.Attack.IsPressed())
        {
            manager.minigame();
            MiniGame.SetActive(true);
        }
    }
    public void HideActivity()
    {
        MiniGame.SetActive(false);
        if (good)
        {
            AudioManager.Instance.Play(audio);
        }
    }
}
