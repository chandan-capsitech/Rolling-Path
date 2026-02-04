using UnityEngine;

public class Destroyer : MonoBehaviour
{
    private Transform playerTransform;
    [SerializeField] private float offset = 10.0f;
    void Start()
    {
        playerTransform = GameObject.Find("Player").GetComponent<Transform>();
    }

    void LateUpdate()
    {
        Vector3 cubePos = transform.position;
        cubePos.z = playerTransform.position.z + offset;

        transform.position = cubePos;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Obstacles"))
        {
            Destroy(other.gameObject);
        }
    }
}