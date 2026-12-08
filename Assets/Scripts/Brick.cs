using System;
using Unity.VisualScripting;
using UnityEngine;

public class Brick : MonoBehaviour
{
    GameManager gm;
    
    public int hits = 1;
    public int points = 1;
    public GameObject lifePowerUpPrefab;
    public GameObject paddlePowerUpPrefab;
    public GameObject multiBallPowerUpPrefab;
    public GameObject piercingPowerUpPrefab;

    private SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject o = GameObject.FindGameObjectWithTag("GameController");
        gm = o.GetComponent<GameManager>();

        sr = GetComponent<SpriteRenderer>();

        UpdateColor();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<Ball>() != null)
        {
            Ball ball = other.gameObject.GetComponent<Ball>();
            
            if (ball != null && ball.piercing)
            {
                hits = 0;

                ball.piercingBricksLeft--;

                if (ball.piercingBricksLeft <= 0)
                {
                    ball.piercing = false;
                }
            }
            else
            {
                hits--;
            }
            
            UpdateColor();

            if (hits <= 0)
            {
                gm.AddScore(points);
                gm.BreakBrick();
                int random = UnityEngine.Random.Range(0,100);

                if(random < 10)
                {
                    Instantiate(lifePowerUpPrefab, transform.position, Quaternion.identity);
                }
                else if(random < 20)
                {
                    Instantiate(paddlePowerUpPrefab, transform.position, Quaternion.identity);
                }
                else if(random < 30)
                {
                    Instantiate(multiBallPowerUpPrefab, transform.position, Quaternion.identity);
                }
                else if(random < 40)
                {
                    Instantiate(piercingPowerUpPrefab, transform.position, Quaternion.identity);
                }

                Destroy(this.gameObject);
            }
        }
    }
    void UpdateColor()
    {
        if (hits == 3)
        {
            sr.color = Color.red;
        }
        else if (hits == 2)
        {
            sr.color = Color.yellow;
        }
        else
        {
            sr.color = Color.green;
        }
    }
}
