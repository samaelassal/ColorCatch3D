using UnityEngine;

public class CameraController1 : MonoBehaviour
{
    public GameObject player;  // Drag your Player here in Inspector
    private Vector3 offset;

    void Start()
    {
        offset = transform.position - player.transform.position;
    }

    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}

