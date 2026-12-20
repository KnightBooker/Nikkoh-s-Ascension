using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIGameManager : MonoBehaviour
{
    public bool isPlayer_dead;
    public GameObject touch_screen;
    public GameObject game_over_screen_ui;
    public GameObject score_counter_displayUI;
    public GameObject homeButton;
    public GameObject returnTo_homeDecision;
    public float gameOver_delay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Screen.orientation = ScreenOrientation.Portrait;
        gameOver_delay = 2;
        isPlayer_dead = false;
        Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        gameOver_activation();
    }

    public void Start_button()
    {
        Time.timeScale = 1;
        touch_screen.SetActive(false);
        score_counter_displayUI.SetActive(true);
        homeButton.SetActive(true);
        if(GameObject.FindGameObjectWithTag("Player") != null)
        {
            GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>().can_jump = true;
        }
        if(GameObject.FindGameObjectWithTag("Player") != null)
        {
            GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>().canI_play = true;
        }
        if(GameObject.FindGameObjectWithTag("PlayerPepa") != null)
        {
            GameObject.FindGameObjectWithTag("PlayerPepa").GetComponent<PlayerPepaMovement>().can_jump = true;
        }
        if(GameObject.FindGameObjectWithTag("PlayerPepa") != null)
        {
            GameObject.FindGameObjectWithTag("PlayerPepa").GetComponent<PlayerPepaMovement>().canI_play = true;
        }
    }

    private void gameOver_activation()
    {
        if(isPlayer_dead == true)
        {
            if(gameOver_delay <= 0)
            {
                homeButton.SetActive(false);
                game_over_screen_ui.SetActive(true);
            score_counter_displayUI.SetActive(false);
            gameOver_delay += 2;
            }
            else
            {
                gameOver_delay -= Time.deltaTime;
            }
            
        }
        
    }

    public void returnToMenu_button()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void playAgain_button()
    {
        SceneManager.LoadScene("FlappyDog");
    }

    public void returnTo_menu_yesButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("SampleScene");
    }

    public void returnTo_menu_noButton()
    {
        Time.timeScale = 1;
        if(GameObject.FindGameObjectWithTag("Player") != null)
        {
             GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>().can_jump = true;
        }
        if(GameObject.FindGameObjectWithTag("PlayerPepa") != null)
        {
            GameObject.FindGameObjectWithTag("PlayerPepa").GetComponent<PlayerPepaMovement>().can_jump = true;
        }
        returnTo_homeDecision.SetActive(false);
        score_counter_displayUI.SetActive(true);
    }

    public void openMenu_decision()
    {
        Time.timeScale = 0;
        if(GameObject.FindGameObjectWithTag("Player") != null)
        {
          GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>().can_jump = false;  
        }
        if(GameObject.FindGameObjectWithTag("PlayerPepa") != null)
        {
           GameObject.FindGameObjectWithTag("PlayerPepa").GetComponent<PlayerPepaMovement>().can_jump = false;
        }
        returnTo_homeDecision.SetActive(true);
        score_counter_displayUI.SetActive(false);
    }
    

        
    
}

    
