using UnityEngine;

public class CliffJumpObstacleSpawner : MonoBehaviour
{
    public GameObject obstacle1;
    public GameObject obstacle2;
    public GameObject obstacle3;
    public GameObject obstacle4;
    public GameObject obstacle5;
    private int rotation;
    private float rotationCooldown;
    private float obstacleCooldown_spawn;
    public bool advancedState;
    public float cliffScore_cooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        advancedState = false;
        obstacleCooldown_spawn = 0;
        rotationCooldown = 0;
    }

    // Update is called once per frame
    void Update()
    {
        cliffScore_cooldown = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<CliffJumpScoreManager>().cliffObstacle_cooldownSpeed;
        if(rotationCooldown <= 0)
        {
            rotation = Random.Range(1, 6);
            rotationCooldown += 1;
        }
        else
        {
            rotationCooldown -= Time.deltaTime;
        }
        obstacleSpawner_cliff();
    }

    void obstacleSpawner_cliff()
    {
        if(obstacleCooldown_spawn <= 0)
        {
            if(rotation == 1)
        {
            Instantiate(obstacle1, new Vector2(15.12f, Random.Range(-6.14f, -3.99f)), Quaternion.identity);
            obstacleCooldown_spawn = cliffScore_cooldown;
        }
            if(rotation == 2)
            {
                Instantiate(obstacle2, new Vector2(15.12f, Random.Range(-6.14f, -3.99f)), Quaternion.identity);
                obstacleCooldown_spawn = cliffScore_cooldown;
            } 
            if(rotation == 3)
            {
                Instantiate(obstacle3, new Vector2(15.12f, Random.Range(-6.14f, -3.99f)), Quaternion.identity);
                obstacleCooldown_spawn = cliffScore_cooldown;
            }
            if(rotation == 4)
            {
                Instantiate(obstacle4, new Vector2(15.12f, Random.Range(-6.14f, -3.99f)), Quaternion.identity);
                obstacleCooldown_spawn = cliffScore_cooldown;
            }
            if(rotation == 5 && advancedState == false)
            {
                Instantiate(obstacle1, new Vector2(15.12f, Random.Range(-6.14f, -3.99f)), Quaternion.identity);
                obstacleCooldown_spawn = cliffScore_cooldown;
            }
            if(rotation == 5 && advancedState == true)
            {
                Instantiate(obstacle5, new Vector2(15.12f, Random.Range(-6.14f, -3.99f)), Quaternion.identity);
                obstacleCooldown_spawn = cliffScore_cooldown;
            }
        }
        else
        {
            obstacleCooldown_spawn -= Time.deltaTime;
        }
       
    }

    
}


