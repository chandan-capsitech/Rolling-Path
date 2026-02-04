using UnityEngine;

public class LaneMovement : MonoBehaviour
{
    private Transform playerTransform;
    private float offset = 100.0f;
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    void LateUpdate()
    {
        Vector3 lanePos = transform.position;
        lanePos.z = playerTransform.position.z + offset;

        transform.position = lanePos;
    }
}