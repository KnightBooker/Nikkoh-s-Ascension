using UnityEngine;
using UnityEngine.UI;
public class CloudBehaviour : MonoBehaviour
{
    RectTransform rect;
    public float left_cloud_speed = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(GetComponent<Image>(), 10);
        rect = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Cloud_movement();
    }

    private void Cloud_movement()
    {
        rect.anchoredPosition += new Vector2(Time.deltaTime * left_cloud_speed, 0);
    }
}
