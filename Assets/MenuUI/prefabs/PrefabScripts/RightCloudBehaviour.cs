using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class RightCloudBehaviour : MonoBehaviour
{
    public GameObject left_square;
    public float right_cloud_speed = 500;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(this.gameObject, 10);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Cloud_movement2();
    }

    private void Cloud_movement2()
    {
        transform.position += new Vector3(-right_cloud_speed * Time.deltaTime, 0, 0);
    }
}
