using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIGameManager : MonoBehaviour
{
    public bool isPlayer_dead;
    public GameObject touch_screen;
    public GameObject game_over_screen_ui;
    public GameObject score_counter_displayUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
    }

    private void gameOver_activation()
    {
        if(isPlayer_dead == true)
        {
            game_over_screen_ui.SetActive(true);
            score_counter_displayUI.SetActive(false);
        }
    }

    public void returnToMenu_button()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void playAgain_button()
    {
        SceneManager.LoadScene("GameItself");
    }
    

        
    
}

    
