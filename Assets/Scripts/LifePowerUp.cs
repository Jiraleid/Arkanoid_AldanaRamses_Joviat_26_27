using UnityEngine;

public class LifePowerUp : MonoBehaviour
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
            GameObject o = GameObject.FindGameObjectWithTag("GameController");

            GameManager gm = o.GetComponent<GameManager>();

            gm.AddLife();

            Destroy(gameObject);
        }
    }
}
