using UnityEngine;
using UnityEngine.UI;
public class ScoreLeader : MonoBehaviour
{
    public float obstacles_globalSpeed;
    public float balloons_globalSpeed;
    public float clouds_globalSpeed;
    public float background_globalSpeed;
    public float Score_total;
    public Text in_game_scoreCounter;
    public Text gameOver_scoreCounter;
    void Start()
    {
        obstacles_globalSpeed = 1;
        balloons_globalSpeed = 0.3f;
        clouds_globalSpeed = 1;
        background_globalSpeed = 0.5f;
    }

    void Update()
    {
        in_game_scoreCounter.text = Score_total.ToString();
    gameOver_scoreCounter.text = Score_total.ToString();
    }
}


