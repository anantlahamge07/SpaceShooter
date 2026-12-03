using UnityEngine;
using UnityEngine.UIElements;

public class Asteroid : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float speed = 9.0f;
    private float bottomEdge = -5.3f;

    private float rangeX = 8.0f;


    private float topEdge = 5.3f; // spawn location
    
    void Start()
    {
        this.ResetAsteroid();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < bottomEdge)
        {
            this.ResetAsteroid();
        }
        transform.Translate(Vector3.down * speed * Time.deltaTime);

    }

    public void ResetAsteroid()
    {
        // random speed
        speed = Random.Range(3.0f, 9.0f);

        // random x position
        float randomX = Random.Range(-rangeX, rangeX);
        transform.position = new Vector3(randomX, topEdge, transform.position.z);

        // random size
        float randomSize = Random.Range(4.0f, 7.0f);
        transform.localScale = new Vector3(randomSize, randomSize, randomSize);

    }
}
