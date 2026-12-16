using Unity.VisualScripting;
using UnityEngine;

public class LookAt : MonoBehaviour
{
    public Transform player;
    void Update()
    {
        transform.LookAt(new Vector3(player.position.x,-player.position.y,player.position.z));
    }
}
