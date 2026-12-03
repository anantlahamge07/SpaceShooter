using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // speed of the player
    private float speed = 11.0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float amountToMove = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        float rightEdge = 9.544858f;
        float leftEdge = -9.544858f;
        float currentX = transform.position.x;
        float currentY = transform.position.y;
        float currentZ = transform.position.z;
        if (currentX <= leftEdge)
        {
            transform.position = new Vector3(rightEdge, currentY, currentZ);
        } else if(currentX >= rightEdge)
        {
            transform.position = new Vector3(leftEdge, currentY, currentZ);
        }
        transform.Translate(Vector3.right * amountToMove);
    }
}
