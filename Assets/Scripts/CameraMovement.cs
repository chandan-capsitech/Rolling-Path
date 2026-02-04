using UnityEngine;

public class CameraMovement : MonoBehaviour
{

    private Transform playerTransform;
    private float offset = -4f;
    void Start()
    {
        playerTransform = GameObject.Find("Player").GetComponent<Transform>();
    }

    void LateUpdate()
    {

        if (playerTransform == null) return;

        Vector3 cameraPos = transform.position;
        cameraPos.z = playerTransform.position.z + offset;

        transform.position = cameraPos;
    }
}