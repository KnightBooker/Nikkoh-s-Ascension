using UnityEngine;
using UnityEngine.UI;
public class SongBehaviour : MonoBehaviour
{
    public AudioSource holySong;
    public GameObject soundOn;
    public GameObject soundOff;
    public bool isAudio_enabled;
public static int memoryHolder = 1;
    void Start()
    {
        Application.targetFrameRate = 60;
        DontDestroyOnLoad(this.gameObject);
        DontDestroyOnLoad(GameObject.FindGameObjectWithTag("SoundButton"));
        isAudio_enabled = true;
            holySong.Play(); 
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
         if(memoryHolder > 1)
        {
            Destroy(this.gameObject);
        }
    }    
}
