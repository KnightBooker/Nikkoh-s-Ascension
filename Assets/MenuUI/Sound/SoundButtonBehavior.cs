using UnityEngine;

public class SoundButtonBehavior : MonoBehaviour
{
    public AudioSource holySong;
    public GameObject soundOn;
    public GameObject soundOff;
    public bool isAudio_enabled;
    public static SoundButtonBehavior uniqueObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isAudio_enabled = true;
        Application.targetFrameRate = 60;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Mute_Sound()
    {
        holySong.Pause();
        isAudio_enabled = false;
        soundOff.SetActive(false);
        soundOn.SetActive(true);
    }

    public void Enable_Sound()
    {
        holySong.UnPause();
        isAudio_enabled = true;
        soundOn.SetActive(false);
        soundOff.SetActive(true);
    }

    void Awake()
    {
        if(uniqueObject != null && uniqueObject != this.gameObject)
        {
            Destroy(this.gameObject);
        }
        else
        {
            holySong.Play();
            uniqueObject = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}
