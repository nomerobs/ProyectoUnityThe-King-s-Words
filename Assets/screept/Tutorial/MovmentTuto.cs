using UnityEngine;

public class MovmentTuto : MonoBehaviour
{
    public MainCamera sensibility;
    public GameObject next;
    private float SensBase;
    private void Awake()
    {
        SensBase = sensibility.sensibilidadRaton;
        sensibility.sensibilidadRaton = 0;
    }
    void Update()
    {
        if (Input.anyKeyDown)
        {
            sensibility.sensibilidadRaton = SensBase;
            next.SetActive(true);
            Destroy(gameObject);
        }
    }
}
