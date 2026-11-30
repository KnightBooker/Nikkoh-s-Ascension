using UnityEngine;

public class RightCloudGameBehaviour : MonoBehaviour
{
    public float right_cloud_background_speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, 17);
    }

    // Update is called once per frame
    void Update()
    {
        right_cloud_background_speed = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().clouds_globalSpeed;
        transform.position += new Vector3(-right_cloud_background_speed * Time.deltaTime, 0, 0);
    }
}
