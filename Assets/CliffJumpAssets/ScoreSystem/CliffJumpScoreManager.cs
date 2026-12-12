using UnityEngine;

public class CliffJumpScoreManager : MonoBehaviour
{
    public float cliffScore_value;
    public float cliffBackground_globalSpeed;
    public float cliffObstacle_globalSpeed;
    public float cliffObstacle_cooldownSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cliffObstacle_globalSpeed = 7;
        cliffBackground_globalSpeed = 7;
    }

    // Update is called once per frame
    void Update()
    {
        Score_Cooldown();
        cliffObstacle_globalSpeed = (cliffScore_value / 20) + 5;
        cliffBackground_globalSpeed = (cliffScore_value / 20) + 5;
        cliffScore_value += Time.deltaTime * 3;
    }

    private void Score_Cooldown()
    {
        if(cliffScore_value < 90)
        {
            cliffObstacle_cooldownSpeed = 1.5f;
        }
        if(cliffScore_value >= 90 && cliffScore_value < 180)
        {
            cliffObstacle_cooldownSpeed = 2.5f;
        }
        if(cliffScore_value >= 180 && cliffScore_value < 360)
        {
            cliffObstacle_cooldownSpeed = 1.8f;
        }
        if(cliffScore_value >= 360 && cliffScore_value < 540)
        {
            cliffObstacle_cooldownSpeed = 1.2f;
        }
        if(cliffScore_value >= 540)
        {
            cliffObstacle_cooldownSpeed = 0.9f;
        }
    }
}
