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
        transform.Translate(Vector3.right * amountToMove);
    }
}
