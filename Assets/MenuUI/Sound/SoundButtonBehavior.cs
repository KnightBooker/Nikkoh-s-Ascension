using System.Threading.Tasks;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundButtonBehavior : MonoBehaviour
{
    public AudioSource holySong;
    public GameObject soundOn;
    public GameObject soundOff;
    public bool isAudio_enabled;
    public static SoundButtonBehavior uniqueObject;
    UnityEngine.SceneManagement.Scene actualScene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isAudio_enabled = true;
        Application.targetFrameRate = 60;
    }

    // Update is called once per frame
    void Update()
    {
        actualScene = SceneManager.GetActiveScene();
    if(actualScene.name == "CliffJump")
        {
            soundOn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1122.93f, 500);
            soundOff.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1190.93f, 500);
        }
        else
        {
            soundOn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-368, 646.9999f);
            soundOff.GetComponent<RectTransform>().anchoredPosition = new Vector2(-436, 646.9999f);
        }
        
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
