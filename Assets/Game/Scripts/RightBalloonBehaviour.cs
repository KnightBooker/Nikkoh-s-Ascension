using UnityEngine;

public class RightBalloonBehaviour : MonoBehaviour
{
    public float right_balloon_speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Destroy(this.gameObject, 35);
    }

    // Update is called once per frame
    void Update()
    {
        right_balloon_speed = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().balloons_globalSpeed;
        transform.position += new Vector3(-right_balloon_speed * Time.deltaTime, 0, 0);
    }
}
