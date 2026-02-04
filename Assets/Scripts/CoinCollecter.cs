using UnityEngine;

public class CoinCollecter : MonoBehaviour
{
    private Transform playerTransform;
    [SerializeField] private float offset = -20.0f;

    int i = 1;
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

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.name == "Coin")
    //    {
    //        Destroy(other.gameObject);
    //        print("coin collect " + i++);
    //    }
    //}
}
