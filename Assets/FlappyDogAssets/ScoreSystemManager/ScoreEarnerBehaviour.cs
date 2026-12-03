using UnityEngine;

public class ScoreEarnerBehaviour : MonoBehaviour
{
    private float Score_number;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Score_number = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().Score_total;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player" || collision.gameObject.tag == "PlayerPepa")
        {
            GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().background_globalSpeed += (Score_number / 6000);
            GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().clouds_globalSpeed += (Score_number / 5500);
            GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().balloons_globalSpeed += (Score_number / 5000);
            GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().obstacles_globalSpeed += (Score_number / 20000);
        }
        
            
        
    }
}
