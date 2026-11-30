using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Animator player_anim;
    public bool can_jump;
    public GameObject ui_manager;
    public AudioSource move_sound;
    public AudioSource dog_bark;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        can_jump = true;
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
           if(GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SongBehaviour>().isAudio_enabled == true)
            {
                move_sound.Play();
            }
           GetComponent<Rigidbody2D>().AddForce(Vector2.up * 5, ForceMode2D.Impulse); 
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Barrier")
        {
            can_jump = false;
            ui_manager.GetComponent<UIGameManager>().isPlayer_dead = true;
        }
        if(collision.gameObject.tag == "ScoreEarner")
        {
            if(GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SongBehaviour>().isAudio_enabled == true)
            {
                dog_bark.Play();
            }
            GameObject.FindGameObjectWithTag("Score_manager").GetComponent<ScoreLeader>().Score_total += 200;

        }
    }
}
