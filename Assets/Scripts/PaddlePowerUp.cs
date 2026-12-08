using UnityEngine;

public class PaddlePowerUp : MonoBehaviour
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
            
            other.transform.localScale =
                new Vector3(
                    other.transform.localScale.x * 2f,
                    other.transform.localScale.y,
                    other.transform.localScale.z
                );
            
            StartCoroutine(ReturnSize(other.gameObject));

            //Destroy(gameObject);
        }
    }
    private System.Collections.IEnumerator ReturnSize(GameObject paddle)
    {
        yield return new WaitForSeconds(10f);

        paddle.transform.localScale =
            new Vector3(
                3.4087f,
                0.6115f,
                1f
            );
    }
}
