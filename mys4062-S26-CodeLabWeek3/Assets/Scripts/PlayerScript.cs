using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript instance;
   
    

    // Start is called once before the first Update after this MonoBehaviour is created.
    void Start()
    {
        // If no instance exists, set this as the singleton and prevent it from being destroyed on scene load.
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            
        }
        else
        {
            // If another instance already exists, destroy this duplicate to enforce a single instance.
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            GameManager.instance.Currentmoney += 1; //access  score here to update  it
            //Destroy(collision.gameObject); //destroys the  coin, not the player
            collision.gameObject.transform.position = new Vector3(Random.Range(-8,8), Random.Range(11, 15), 0);
            Debug.Log("Hit: " + collision.gameObject.name);
            
            
            Rigidbody rbCoin = collision.gameObject.GetComponent<Rigidbody>(); //acces rb of the coin
            rbCoin.linearVelocity = Vector3.zero; //reset the velocity/movemnt after bein teleported back off screen
        }
    }
}
