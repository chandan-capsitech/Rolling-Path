using UnityEngine;

public class PathSpawner : MonoBehaviour
{
    [SerializeField] private Transform otherPlaneTransform;
    private Transform playerTransform;

    private float halfLength = 100.0f;

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    void Update()
    {
        if (playerTransform.position.z > transform.position.z + halfLength + 10.0f)
        {
            transform.position = new Vector3(0, 0, otherPlaneTransform.position.z + halfLength * 2);
        }
    }
}