
using UnityEngine;
public class BackgroundBehavior : MonoBehaviour
{
    public GameObject background;
    public float backgroundSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        backgroundSpeed = GameObject.FindGameObjectWithTag("Score_manager").GetComponent<CliffJumpScoreManager>().cliffBackground_globalSpeed;
        transform.position += new Vector3(-backgroundSpeed * Time.deltaTime, 0, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "BackgroundKiller")
        {
            Destroy(this.gameObject);
        }
        if(collision.gameObject.tag == "BackgroundSpawner")
        {
            Instantiate(background, new Vector2(24.60235f, 0.0281798f), Quaternion.identity);
        }
    }



}

