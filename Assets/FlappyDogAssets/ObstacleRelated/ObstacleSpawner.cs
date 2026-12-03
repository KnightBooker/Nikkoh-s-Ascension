using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public bool advancedState;
    public GameObject obstaclePillar;
    public GameObject obstacleDog_paw;
    public GameObject obstacleDog_bone;
    public GameObject advanced_obstaclePillar;
    public GameObject advanced_obstacleDog_paw;
    public GameObject advanced_obstacleDog_bone;
    public float randomRange_cooldown;
    public float advanced_randomRange_cooldown;
    public float rotation_value;
    public float obstacle_cooldown;
    public float scoreTotal;
    private float advancedRotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        advanced_randomRange_cooldown = 0;
        obstacle_cooldown = 0;
        randomRange_cooldown = 0;
        advancedState = false;
    }

    // Update is called once per frame
    void Update()
    {
        scoreTotal = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().Score_total;
        Advanced_randomRange_cooldown();
        Random_range_Cooldown();
        obstacleSpawner_cooldown();
        if(scoreTotal >= 2000)
        {
            advancedState = true;
        }
    }

    private void obstacle_spawner()
    {
        if(rotation_value == 1)
        {
            Instantiate(obstaclePillar, new Vector3(5.05f, Random.Range(-3.63f, -0.06f), 0), Quaternion.identity);
            obstacle_cooldown += 10 - (scoreTotal / 500);
        }
        if(rotation_value == 2)
        {
            Instantiate(obstacleDog_paw, new Vector3(5.05f, Random.Range(-3.63f, -0.06f), 0), Quaternion.identity);
            obstacle_cooldown += 10 - (scoreTotal / 500);
        }
        if(rotation_value == 3)
        {
            Instantiate(obstacleDog_bone, new Vector3(5.05f, Random.Range(-3.63f, -0.06f), 0), Quaternion.identity);
            obstacle_cooldown += 10 - (scoreTotal / 500);
        }
        if(rotation_value == 4 && advancedState == false || rotation_value == 5 && advancedState == false || rotation_value == 6 && advancedState == false)
        {
            randomRange_cooldown = 0;
        }
        if(rotation_value == 4 && advancedState == true || rotation_value == 5 && advancedState == true || rotation_value == 6 && advancedState == true)
        {
            if(advancedRotation == 1)
            {
                Instantiate(advanced_obstacleDog_paw, new Vector3(5.04f, -3.15f, 0), Quaternion.identity);
            obstacle_cooldown += 10 - (scoreTotal / 500);
            }
            if(advancedRotation == 2)
            {
                Instantiate(advanced_obstacleDog_bone, new Vector3(5.04f, -3.15f, 0), Quaternion.identity);
            obstacle_cooldown += 10 - (scoreTotal / 500);
            }
            if(advancedRotation == 3)
            {
                Instantiate(advanced_obstaclePillar, new Vector3(5.04f, -3.15f, 0), Quaternion.identity);
            obstacle_cooldown += 10 - (scoreTotal / 500);
            }
        }
    }

    private void Random_range_Cooldown()
    {
        if(randomRange_cooldown <= 0)
        {
            rotation_value = Random.Range(1, 7);
            randomRange_cooldown += 9 - (scoreTotal / 500);
        }
        else
        {
            randomRange_cooldown -= Time.deltaTime;
        }
    }

    private void obstacleSpawner_cooldown()
    {
        if(obstacle_cooldown <= 0)
        {
            obstacle_spawner();
        }
        else
        {
            obstacle_cooldown -= Time.deltaTime;
        }
    }

    private void Advanced_randomRange()
    {
        advancedRotation = Random.Range(1, 4);
    }

    private void Advanced_randomRange_cooldown()
    {
        if(advanced_randomRange_cooldown <= 0)
        {
            Advanced_randomRange();
            advanced_randomRange_cooldown += 9 - (scoreTotal / 500);
        }
        else
        {
            advanced_randomRange_cooldown -= Time.deltaTime;
        }
    }
}
