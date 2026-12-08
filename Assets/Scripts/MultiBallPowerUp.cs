using UnityEngine;

public class MultiBallPowerUp : MonoBehaviour
{
    public float fallSpeed = 2f;

    public GameObject ballPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Ball originalBall = FindFirstObjectByType<Ball>();

            if (originalBall != null)
            {
                Vector3 pos = originalBall.transform.position;

                GameObject b1 = Instantiate(ballPrefab, pos, Quaternion.identity);
                GameObject b2 = Instantiate(ballPrefab, pos, Quaternion.identity);

                Rigidbody2D rb1 = b1.GetComponent<Rigidbody2D>();
                Rigidbody2D rb2 = b2.GetComponent<Rigidbody2D>();

                rb1.linearVelocity = Vector2.zero;
                rb2.linearVelocity = Vector2.zero;

                rb1.AddForce(new Vector2(-1, 1).normalized * 300);
                rb2.AddForce(new Vector2(1, 1).normalized * 300);
            }

            Destroy(gameObject);
        }
    }
}
