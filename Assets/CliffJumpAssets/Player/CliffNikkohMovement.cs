using UnityEngine;

public class CliffNikkohMovement : MonoBehaviour
{
    public Animator nikkohAnims;
    public int groundDetector;
    public bool canPlayer_move;
    public bool isPlayer_onGround;
    public AudioSource jumpSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canPlayer_move = false;
        isPlayer_onGround = true;
    }

    // Update is called once per frame
    void Update()
    {
        canPlayer_move = GameObject.FindGameObjectWithTag("DeathCollider").GetComponent<CliffPLayerDeath>().cliffCan_playerMove;
        if (Input.GetKeyDown(KeyCode.Space) && groundDetector != 0 && canPlayer_move == true || Input.GetMouseButtonDown(0) && groundDetector != 0 && canPlayer_move == true)
        {
            if(GameObject.FindGameObjectWithTag("SoundButtonBehavior").GetComponent<SoundButtonBehavior>().isAudio_enabled == true)
            {
                jumpSound.Play();
            }
            isPlayer_onGround = false;
            groundDetector -= 1;
            nikkohAnims.Play("nikkohSkate_jumping", -1, 0f);
            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 15);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Barrier")
        {
            isPlayer_onGround = true;
                nikkohAnims.Play("nikkohSkate_idle", -1, 0f);
            groundDetector = 2;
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
