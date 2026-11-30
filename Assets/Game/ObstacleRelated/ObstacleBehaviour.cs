using UnityEngine;

public class ObstacleBehaviour : MonoBehaviour
{
    public float obstacle_speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, 25);
    }

    // Update is called once per frame
    void Update()
    {
        obstacle_speed = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().obstacles_globalSpeed;
        transform.position += new Vector3(-obstacle_speed * Time.deltaTime, 0, 0);
    }
}
