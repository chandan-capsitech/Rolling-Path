using UnityEngine;

public class StartRotation : MonoBehaviour
{
    int i = 1;
    void Start()
    {

    }

    void Update()
    {
        transform.Rotate(0, 1, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "CoinDestroyer")
        {
            Destroy(gameObject);
        }
    }
}