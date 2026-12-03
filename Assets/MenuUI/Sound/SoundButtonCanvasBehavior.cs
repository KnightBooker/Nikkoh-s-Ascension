using UnityEngine;

public class SoundButtonCanvasBehavior : MonoBehaviour
{
    public static SoundButtonCanvasBehavior unique_canvasBehavior;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Awake()
    {
        if(unique_canvasBehavior != null && unique_canvasBehavior != this.gameObject)
        {
            Destroy(this.gameObject);
        }
        else
        {
            unique_canvasBehavior = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}
