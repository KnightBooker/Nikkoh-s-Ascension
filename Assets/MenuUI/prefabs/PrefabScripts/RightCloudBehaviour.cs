using UnityEngine;
using UnityEngine.UI;
public class RightCloudBehaviour : MonoBehaviour
{
    public RectTransform rect1;
    public float right_cloud_speed = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(GetComponent<Image>(), 10);
        rect1 = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Cloud_movement2();
    }

    private void Cloud_movement2()
    {
        rect1.anchoredPosition += new Vector2(-right_cloud_speed * Time.deltaTime, 0);
    }
}
