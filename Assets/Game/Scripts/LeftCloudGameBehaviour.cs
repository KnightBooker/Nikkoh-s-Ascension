using UnityEngine;

public class LeftCloudGameBehaviour : MonoBehaviour
{
    public float left_cloud_background_speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        left_cloud_background_speed = 1;
        Destroy(this.gameObject, 17);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(left_cloud_background_speed * Time.deltaTime, 0, 0);
    }
}
