using UnityEngine;

public class CoinScript : MonoBehaviour
{
    private Rigidbody rb; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.position.y < -10)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = new Vector3(Random.Range(-8,8), Random.Range(11, 15), 0);
            
        }
    }
}
