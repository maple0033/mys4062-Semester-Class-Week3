using UnityEngine;
using System.IO;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    const string DIR_DATA = "/Data/"; //folder we will put our data file into
    const string FILE_SCORES = DIR_DATA + "highScore.txt"; //file we will put data into
    
    const string KeyScore = "Score";
    const string KeyForTheHighScorePlayerPref = "High Score";
    
    private int currentmoney;
    [SerializeField] int targetmoney = 5;

    public int Currentmoney //C# Property that is a wrapper around "score",
        //must be a capitalized version of that  
    {
        set //gets called whenever Score is set
        {
            Debug.Log("Money At Start: " + value);

            currentmoney = value; //sets the var "score" to the value of Score

            //Replaced PlayerPrefs with File IO
            PlayerPrefs.SetInt(KeyScore,
                currentmoney); //Saving the score to player prefs so it can be retrieved later (even after closing the game)

            Savings += 1;
        }
        get
        {
            currentmoney = PlayerPrefs.GetInt(KeyScore, 0); //Retrieving the score from player prefs
            
            Debug.Log("Updated Money: " + currentmoney);
            return currentmoney;  //return the value of the "score" var
        }
    }

    private int savings;

    public int Savings 
    {
        set
        {
            Debug.Log("Money At End: " + value);
            savings = value;

            string fileContents = savings + ""; //turn the score into a string we can put in a file
            
            string fullFilePath = Application.dataPath + FILE_SCORES;

            Debug.Log(fullFilePath);

            if (!File.Exists(fullFilePath)) //if we haven't saved already
            {
                //create the folder to save
                Directory.CreateDirectory(Application.dataPath + DIR_DATA);
            }

            //Save the fileContents (highScore string) to the file "highScore.txt"
            File.WriteAllText(fullFilePath, fileContents);
        }
        
        get
        {


            //getting the path to the highScore.txt file -- we need to know where it is
            string fullFilePath = Application.dataPath + FILE_SCORES;


            //if there is no file 
            if (!File.Exists(fullFilePath))
            {
                savings = 1; //default high score is 1 
            }
            else //otherwise
            {
                //get the contents out of the highScore file this read it
                string fileContents = File.ReadAllText(fullFilePath);

                //turn the string version of those contents into an int
                savings = int.Parse(fileContents);
            }

            return savings;
        }
    }
    public int currentLevel = 0;

    // Singleton instance so the GameManager persists and is globally accessible
    public static GameManager instance;

    // UI where to drag
    public TMP_Text scoreText;

    // Template string used to format the displayed score and target
    string defaultScoreText = "Current Cash: <score> Savings: <high>";


    void Start()
    {
        Currentmoney = 0;
        
        // Establish singleton: keep the first instance and destroy duplicates
        if (instance == null)
        {
            instance = this;
            // Prevent this GameObject from being destroyed when loading new scenes
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Destroy duplicate GameManager instances to enforce single instance
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        string updatedScoreText = defaultScoreText;

        // Replace placeholders with current values
        updatedScoreText = updatedScoreText.Replace("<score>", Currentmoney + ""); //always use the property to make sure the value is properly loaded
        updatedScoreText = updatedScoreText.Replace("<high>", Savings + "");

        // Update the UI text if assigned (avoid null reference)
        if (scoreText != null)
        {
            scoreText.text = updatedScoreText;
        }
        
        if (currentmoney >= targetmoney)
        {
            // Advance to the next level (increment scene index)
            currentLevel++;

            // Increase the target for the next level (example: double it)
            targetmoney = targetmoney * 2;

            // Load the scene with the new index
            SceneManager.LoadScene(currentLevel);
        }
    }
}
