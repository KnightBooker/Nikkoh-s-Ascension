using UnityEngine;

public class InvertedBackgroundBehaviour : MonoBehaviour
{
    public float background_speed2;
    public GameObject background_object;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        background_speed2 = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(-background_speed2 * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "BackgroundReseter")
        {
           Instantiate(background_object, new Vector3(7.78f, -0.04f, 1.459291e-06f), Quaternion.identity);
           Destroy(this.gameObject, 17);
        }
    }
}
