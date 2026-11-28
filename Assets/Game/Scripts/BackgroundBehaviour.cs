using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class BackgroundBehaviour : MonoBehaviour
{
    public float background_speed;
    public GameObject inverted_background_object;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        background_speed = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(-background_speed * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "BackgroundReseter")
        {
           Instantiate(inverted_background_object, new Vector3(7.78f, -0.04f, 1.459291e-06f), Quaternion.identity);
           Destroy(this.gameObject, 17);
        }
    }
}
