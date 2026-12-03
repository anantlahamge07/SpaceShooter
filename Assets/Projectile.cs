using UnityEngine;

public class Projectile : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // the speed of the projectile
    private float speed = 10.0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
        float topEdge = 5.3f;
        if (transform.position.y > topEdge)
        {
            Destroy(gameObject);
        }
    }
}
