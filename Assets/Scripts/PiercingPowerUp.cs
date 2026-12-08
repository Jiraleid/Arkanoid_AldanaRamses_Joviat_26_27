using UnityEngine;

public class PiercingPowerUp : MonoBehaviour
{
    public float fallSpeed = 2f;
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
            Ball[] balls = FindObjectsByType<Ball>(FindObjectsSortMode.None);

            foreach (Ball ball in balls)
            {
                ball.piercing = true;
                ball.piercingBricksLeft = 2;
            }

            Destroy(gameObject);
        }
    }
}
