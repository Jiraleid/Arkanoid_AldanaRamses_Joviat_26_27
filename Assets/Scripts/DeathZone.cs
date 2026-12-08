using System;
using UnityEngine;

public class DeathZone : MonoBehaviour
{


    public GameManager gm;
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.Contains("Ball"))
        {
            Ball[] balls = FindObjectsByType<Ball>(FindObjectsSortMode.None);

            if (balls.Length > 1)
            {
                Destroy(other.gameObject);
            }
            else
            {
                Ball b = other.gameObject.GetComponent<Ball>();

                b.Restart();

                gm.LifeManager();
            }
        }
    }
}
