using UnityEngine;
using System.Collections; // needed for IEnumerator

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // speed of the player
    private float speed = 11.0f;
    // the projectile
    public GameObject projectile;
    private bool burstMode = true;
    private int burstCount = 3; // number of shots fired in burst mode
    private float burstDelay = 0.1f; // time between burst shots
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float amountToMove = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        float rightEdge = 10.0f;
        float leftEdge = -10.0f;
        float currentX = transform.position.x;
        float currentY = transform.position.y;
        float currentZ = transform.position.z;
        // the screenwrap
        if (currentX <= leftEdge)
        {
            transform.position = new Vector3(rightEdge, currentY, currentZ);
        } else if(currentX >= rightEdge)
        {
            transform.position = new Vector3(leftEdge, currentY, currentZ);
        }
        transform.Translate(Vector3.right * amountToMove);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (burstMode)
            {
                // starting the coroutine
                StartCoroutine(FireBurst());
            } else
            {
                Instantiate(projectile, transform.position, Quaternion.identity);
                
            }
            
        }
    }
    IEnumerator FireBurst()
    {
        int i = 0;
        while(i < burstCount)
        {
            Instantiate(projectile, transform.position, Quaternion.identity);
            i++;
            yield return new WaitForSeconds(burstDelay);
            
        }
    }
    }


