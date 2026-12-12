using UnityEngine;

public class ObstacleBehavior : MonoBehaviour
{
    public float obstacleSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        obstacleSpeed = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<CliffJumpScoreManager>().cliffObstacle_globalSpeed;
        transform.position += new Vector3(-obstacleSpeed * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Obstacle Killer")
        {
            Destroy(this.gameObject);
        }
    }
}

