using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class CliffJumpUI : MonoBehaviour
{
    public Text cliffScore_counter;
    public float cliffScore;
    public GameObject cliffGame_overScreen;
    public GameObject cliffScore_numberUI;
    public GameObject cliffHome_panel;
    public GameObject darkBlur;
    public GameObject screenProtector1;
    public GameObject screenProtector2;
    UnityEngine.SceneManagement.Scene actualScene;
    private bool gameOver_activation;
    public Text gameOver_score;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
    Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(actualScene.name == "CliffJump")
        {
            screenProtector1.SetActive(false);
            screenProtector2.SetActive(false);
        }
        actualScene = SceneManager.GetActiveScene();
        gameOver_activation = GameObject.FindGameObjectWithTag("DeathCollider").GetComponent<CliffPLayerDeath>().gameOver_activation;
        cliffScore = (int) GameObject.FindGameObjectWithTag("Score_manager").GetComponent<CliffJumpScoreManager>().cliffScore_value;
        cliffScore_counter.text = cliffScore.ToString();
        gameOver_enabler();
    }

    private void gameOver_enabler()
    {
        if(gameOver_activation == true)
        {
            cliffScore_numberUI.SetActive(false);
            cliffGame_overScreen.SetActive(true);
            gameOver_score.text = cliffScore.ToString();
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

    public void cliffHome_button()
    {
        Time.timeScale = 0;
        cliffHome_panel.SetActive(true);
    }

    public void cliffMenu_panelButton()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void cliffMenu_closePanel()
    {
        Time.timeScale = 1;
        cliffHome_panel.SetActive(false);
    }

    public void touchTo_startButton()
    {
        darkBlur.SetActive(false);
        Time.timeScale = 1;
        GameObject.FindGameObjectWithTag("Score_manager").GetComponent<CliffJumpScoreManager>().canEarn_points = true;
        if(GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_nikkoh == true)
        {
            GameObject.FindGameObjectWithTag("Player").GetComponent<CliffNikkohMovement>().canPlayer_move = true;
        }
        else
        {
            GameObject.FindGameObjectWithTag("Player").GetComponent<CliffPepaMovement>().canPlayer_move = true;
        }
    }
}
