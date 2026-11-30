
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class BackgroundBehaviour : MonoBehaviour
{
    public float background_speed;
    public GameObject inverted_background_object;
    public GameObject inverted_desiderio_object;
    public bool desiderio_spawn;
    private float desiderio_cooldown;
     float score_value;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        desiderio_spawn = false;
        desiderio_cooldown = 5;
        score_value = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().Score_total;
    }

    // Update is called once per frame
    void Update()
    {
        background_speed = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().background_globalSpeed;
        transform.position += new Vector3(-background_speed * Time.deltaTime, 0, 0);
        desiderio_chance_cooldown();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "BackgroundReseter" && desiderio_spawn == false)
        {
           Instantiate(inverted_background_object, new Vector3(7.78f, -0.04f, 1.459291e-06f), Quaternion.identity);
           Destroy(this.gameObject, 17);
        }
        else
        {
            if(collision.gameObject.tag == "BackgroundReseter")
            {
                Instantiate(inverted_desiderio_object, new Vector3(7.78f, -0.04f, 1.459291e-06f), Quaternion.identity);
           Destroy(this.gameObject, 17);
           desiderio_spawn = false; 
           desiderio_cooldown += 5;
            }
           
        }
    }

    private void desiderio_spawner()
    {
        if(Random.Range(0, 1000000) == 5)
        {
            desiderio_spawn = true;
        }
        else
        {
            desiderio_cooldown += 5;
        }
    }

    private void desiderio_chance_cooldown()
    {
       if(desiderio_cooldown <= 0)
        {
            desiderio_spawner();
        }
        else
        {
            desiderio_cooldown -= Time.deltaTime;
        }
    }
}
