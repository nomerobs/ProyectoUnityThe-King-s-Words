using UnityEngine;

public class GuardPared : MonoBehaviour
{
    public LetterCatch letter;
    private void Update()
    {
        gameObject.SetActive(!letter.good);
    }
}
