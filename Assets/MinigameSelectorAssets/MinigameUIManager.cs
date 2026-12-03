using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MinigameUIManager : MonoBehaviour
{
    public GameObject characterSelection_panel;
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

    public void Return_to_titleScreen()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
