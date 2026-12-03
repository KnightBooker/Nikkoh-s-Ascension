using UnityEngine;

public class InvertedBackgroundBehaviour : MonoBehaviour
{
    public float background_speed2;
    public GameObject background_object;
    public GameObject desiderio_background_object;
    public bool desiderio_spawn;
    public float easter_egg_cooldown;
    private float score_value;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        desiderio_spawn = false;
        easter_egg_cooldown = 5;
        score_value = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().Score_total;
    }

    // Update is called once per frame
    void Update()
    {
        background_speed2 = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().background_globalSpeed;
        transform.position += new Vector3(-background_speed2 * Time.deltaTime, 0, 0);
        desiderio_spawn_chance_cooldown();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "BackgroundReseter" && desiderio_spawn == false)
        {
           Instantiate(background_object, new Vector3(7.78f, -0.04f, 1.459291e-06f), Quaternion.identity);
           Destroy(this.gameObject, 17);
        }
        else
        {
            if(collision.gameObject.tag == "BackgroundReseter")
            {
                Instantiate(desiderio_background_object, new Vector3(7.78f, -0.04f, 1.459291e-06f), Quaternion.identity);
           Destroy(this.gameObject, 17);
           desiderio_spawn = false;
           easter_egg_cooldown += 5;
            }
            
        }
    }

    private void desiderio_chance_spawn()
    {
        if(Random.Range(0, 1000000) == 5)
        {
            desiderio_spawn = true;
        }
        else
        {
            easter_egg_cooldown += 5;
        }
    }

    private void desiderio_spawn_chance_cooldown()
    {
        if(easter_egg_cooldown <= 0)
        {
            desiderio_chance_spawn();
        }
        else
        {
            easter_egg_cooldown -= Time.deltaTime;
        }
    }
}
