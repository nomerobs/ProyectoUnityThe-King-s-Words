using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string Escena;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(Escena);
        SceneManager.LoadScene(Escena);
    }
}
