using UnityEngine;
using UnityEngine.UI;
public class CloudBehaviour : MonoBehaviour
{
    public float left_cloud_speed = 500;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, 10);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Cloud_movement();
    }

    private void Cloud_movement()
    {
        transform.position += new Vector3(left_cloud_speed * Time.deltaTime, 0, 0);
    }
}
