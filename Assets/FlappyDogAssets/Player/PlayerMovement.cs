using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Animator player_anim;
    public bool can_jump;
    public GameObject ui_manager;
    public AudioSource move_sound;
    public AudioSource dog_bark;
    public AudioSource hitSound;
    public bool canI_play;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canI_play = false;
        can_jump = false;
        ui_manager = GameObject.FindGameObjectWithTag("UI");
    }

    // Update is called once per frame
    void Update()
    {
        Jump_Movement();
    }

    private void Jump_Movement()
    {
        if (Input.GetMouseButtonDown(0) && can_jump == true || Input.GetKeyDown(KeyCode.Space) && can_jump == true)
        {
           player_anim.Play("player_animation", -1, 0f);
           if(GameObject.FindGameObjectWithTag("SoundButtonBehavior").GetComponent<SoundButtonBehavior>().isAudio_enabled == true)
            {
                if(canI_play == true && GameObject.FindGameObjectWithTag("SoundButtonBehavior").GetComponent<SoundButtonBehavior>().isAudio_enabled == true)
                {
                    move_sound.Play();
                }
            }
           GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 5); 
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Barrier")
        {
            if(canI_play == true && GameObject.FindGameObjectWithTag("SoundButtonBehavior").GetComponent<SoundButtonBehavior>().isAudio_enabled == true)
            {
                hitSound.Play();
            }
            canI_play = false;
            can_jump = false;
            ui_manager.GetComponent<UIGameManager>().isPlayer_dead = true;
        }
        if(collision.gameObject.tag == "ScoreEarner")
        {
            if(GameObject.FindGameObjectWithTag("SoundButtonBehavior").GetComponent<SoundButtonBehavior>().isAudio_enabled == true)
            {
                if(canI_play == true)
                {
                    dog_bark.Play();
                }
            }
            if(GameObject.FindGameObjectWithTag("UI").GetComponent<UIGameManager>().isPlayer_dead == false)
            {
                GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().Score_total += 200;
            }
        }
    }

    void Awake()
    {
        if(GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_nikkoh == false && GameObject.FindGameObjectWithTag("CharacterSelected").GetComponent<CharacterDescision>().isPlayer_pepa == true)
        {
            Destroy(this.gameObject);
        }
    }
}
