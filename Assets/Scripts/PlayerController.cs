using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;

    [SerializeField] private float forwardForce = 20f;     // Forward roll strength
    [SerializeField] private float turnForce = 10f;        // Left/right roll strength
    [SerializeField] private Material[] playerMaterials;
    [SerializeField] private ParticleSystem playerParticle;

    private Renderer playerRenderer;

    private float minX = -4.25f;
    private float maxX = 4.25f;
    private float horizontalInput = 0f;
    private bool isTurningLeft = false;
    private bool isTurningRight = false;
    private bool isMobile;

    //float movement;
    void Start()
    {
        int materialIdx = PlayerPrefs.GetInt("material");
        playerRenderer = GetComponent<Renderer>();
        playerRenderer.material = playerMaterials[materialIdx];

        playerRb = GetComponent<Rigidbody>();
        playerRb.interpolation = RigidbodyInterpolation.Interpolate;
        playerRb.maxAngularVelocity = 10.0f;
        playerRb.maxLinearVelocity = 10.0f;
        playerRb.useGravity = true;

#if UNITY_ANDROID || UNITY_IOS
        isMobile = true;
#else
        isMobile = false;
#endif
    }

    void Update()
    {
        if (isMobile)
        {
            GetInput();
            //print(isMobile);
        }
        else
        {
            horizontalInput = Input.GetAxis("Horizontal");
            //print(isMobile);
        }

        if (UIManager.instance.GetScore() > 30 && UIManager.instance.GetScore() < 50)
        {
            playerRb.maxLinearVelocity = 15.0f;
        }
        if (UIManager.instance.GetScore() >= 50 && UIManager.instance.GetScore() < 75)
        {
            playerRb.maxLinearVelocity = 17.0f;
        }
        if (UIManager.instance.GetScore() >= 75 && UIManager.instance.GetScore() < 100)
        {
            playerRb.maxLinearVelocity = 20.0f;
        }
        if (UIManager.instance.GetScore() >= 100 && UIManager.instance.GetScore() < 125)
        {
            playerRb.maxLinearVelocity = 23.0f;
        }
        if (UIManager.instance.GetScore() >= 100 && UIManager.instance.GetScore() < 150)
        {
            playerRb.maxLinearVelocity = 25.0f;
        }
        if (UIManager.instance.GetScore() >= 150 && UIManager.instance.GetScore() < 300)
        {
            playerRb.maxLinearVelocity = 30.0f;
        }
        if (UIManager.instance.GetScore() >= 300 && UIManager.instance.GetScore() < 500)
        {
            playerRb.maxLinearVelocity = 35.0f;
        }
        if (UIManager.instance.GetScore() >= 500 && UIManager.instance.GetScore() < 1000)
        {
            playerRb.maxLinearVelocity = 45.0f;
        }
        if (UIManager.instance.GetScore() >= 1000)
        {
            playerRb.maxLinearVelocity = 60.0f;
        }
    }

    void GetInput()
    {
        horizontalInput = 0f;

        if (isTurningLeft)
            horizontalInput = -1f;
        if (isTurningRight)
            horizontalInput = 1f;
    }

    void FixedUpdate()
    {
        ApplyMovement();
    }

    void ApplyMovement()
    {
        // Constant forward rolling (around the z-axis)
        playerRb.AddForce(Vector3.forward * forwardForce, ForceMode.Force);

        // Left/right steering (force around x-axis)
        playerRb.AddForce(Vector3.right * horizontalInput * turnForce, ForceMode.Force);

        if (transform.position.x > maxX || transform.position.x < minX)
        {
            transform.position = transform.position + new Vector3(0, 30.0f * Time.deltaTime, 0) * -1;
        }
    }

    public float PlayerSpeed()
    {
        float speed = playerRb.linearVelocity.magnitude * 2.23693629f;
        return speed;
    }

    public void OnLeftDown() => isTurningLeft = true;
    public void OnLeftUp() => isTurningLeft = false;

    public void OnRightDown() => isTurningRight = true;
    public void OnRightUp() => isTurningRight = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Destroyer") || collision.gameObject.CompareTag("Obstacles"))
        {
            UIManager.instance.GameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            Instantiate(playerParticle, transform.position, Quaternion.identity);
            playerParticle.Play();
            UIManager.instance.CollectCoins();
            SoundManager.instance.PlayCoinSFX();
        }
    }
}