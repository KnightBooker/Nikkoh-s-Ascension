using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class CliffJumpUI : MonoBehaviour
{
    public Text cliffScore_counter;
    public float cliffScore;
    public GameObject cliffGame_overScreen;
    private bool gameOver_activation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        gameOver_activation = GameObject.FindGameObjectWithTag("DeathCollider").GetComponent<CliffPLayerDeath>().gameOver_activation;
        cliffScore = (int) GameObject.FindGameObjectWithTag("Score_manager").GetComponent<CliffJumpScoreManager>().cliffScore_value;
        cliffScore_counter.text = cliffScore.ToString();
        gameOver_enabler();
    }

    private void gameOver_enabler()
    {
        if(gameOver_activation == true)
        {
            cliffGame_overScreen.SetActive(true);
        }
    }

    public void returnTo_menuButton()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void playAgain_button()
    {
        SceneManager.LoadScene("CliffJump");
    }
}
