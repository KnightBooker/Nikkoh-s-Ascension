using UnityEngine;

public class AdvancedObstacleBehaviour : MonoBehaviour
{
    public float advanced_obstacle_speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, 25);
    }

    // Update is called once per frame
    void Update()
    {
        advanced_obstacle_speed = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().obstacles_globalSpeed;
        transform.position += new Vector3(-advanced_obstacle_speed * Time.deltaTime, 0, 0);
        transform.position = new Vector3(transform.position.x, Mathf.PingPong(Time.time, 3), transform.position.z);
    }
}
