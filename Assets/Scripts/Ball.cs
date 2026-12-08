using UnityEngine;

public class Ball : MonoBehaviour
{
    public GameObject lblMessage;
    
    private bool showMessage = false;
    public float speed;
    public bool piercing = false;
    public int piercingBricksLeft = 0;
    private Vector3 startPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PushBall();
        startPos = transform.position;
        lblMessage.SetActive(false);
    }

    public void PushBall()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        float randomX = Random.Range(-0.3f, 0.3f);

        Vector2 direction = new Vector2(randomX, -1f);

        rb.AddForce(direction.normalized * speed);
    }

    // Update is called once per frame
    void Update()
    {
        if (showMessage == true)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                lblMessage.SetActive(false);
                PushBall();
            }
        }
    }

    public void Restart()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        transform.position = startPos;
        showMessage = true;
        lblMessage.SetActive(true);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();

            Rigidbody2D rb = GetComponent<Rigidbody2D>();

            rb.linearVelocity += new Vector2(player.currentDirection * 2f, 0);
        }
    }
}
