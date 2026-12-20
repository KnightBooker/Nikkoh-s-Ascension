using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MinigameUIManager : MonoBehaviour
{
    public GameObject characterSelection_panel;
    public GameObject cliffJump_characterSelection_panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FlappyBirdStart()
    {
        characterSelection_panel.SetActive(true);
    }

    public void Close_Character_decision()
    {
        characterSelection_panel.SetActive(false);
    }
    
    public void Close_CliffJump_CharacterDecision()
    {
        cliffJump_characterSelection_panel.SetActive(false);
    }

    public void Pepa_Selection()
    {
        GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_pepa = true;
        GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_nikkoh = false;
        SceneManager.LoadScene("FlappyDog");
    }

    public void Nikkoh_Selection()
    {
        GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_nikkoh = true;
        GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_pepa = false;
        SceneManager.LoadScene("FlappyDog");
    }

    public void CliffJump_NikkohSelection()
    {
        GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_nikkoh = true;
        GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_pepa = false;
        SceneManager.LoadScene("CliffJump");
    }

    public void CliffJump_PepaSelection()
    {
        GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_nikkoh = false;
        GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_pepa = true;
        SceneManager.LoadScene("CliffJump");
    }

    public void Return_to_titleScreen()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("SampleScene");
    }

    public void CliffJumpStart()
    {
        cliffJump_characterSelection_panel.SetActive(true);
    }
    
}
