using UnityEngine;

public class AparecerDesaparecer : MonoBehaviour
{
    public GameObject objetivo;
    private void OnTriggerEnter(Collider other)
    {
        objetivo.SetActive(true);
    }
    private void OnTriggerExit(Collider other)
    {
        objetivo.SetActive(false);
    }
}
