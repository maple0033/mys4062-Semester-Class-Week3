using UnityEngine;
using TMPro;

public class CanvasScript : MonoBehaviour
{
    public static CanvasScript instance;
    public TMP_Text levelText; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

    void Update()
    {
    }
    
}


