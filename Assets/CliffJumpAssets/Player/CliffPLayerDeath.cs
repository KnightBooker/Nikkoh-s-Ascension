using UnityEngine;

public class CliffPLayerDeath : MonoBehaviour
{
    public bool IscliffPlayer_death;
    public bool gameOver_activation;
    public bool cliffCan_playerMove;
    private float deathCooldown;
    public bool cliffGround_detector;
    private bool hitSound_allower;
    public AudioSource hitSound;
    public GameObject characterSelected;
    public Collider2D cliffJumping_collider;
    public Collider2D cliffGround_collider;
    public GameObject homeButton;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Barrier" || collision.gameObject.tag == "Void")
        {
            if(GameObject.FindGameObjectWithTag("SoundButtonBehavior").GetComponent<SoundButtonBehavior>().isAudio_enabled == true && hitSound_allower == true)
            {
                hitSound.Play();
                hitSound_allower = false;
            }
            IscliffPlayer_death = true;
        }
    }

    void Update()
    {
        characterSelected = GameObject.FindGameObjectWithTag("CharacterSelected");
        if(characterSelected.GetComponent<CharacterDescision>().isPlayer_nikkoh == true)
        {
            cliffGround_detector = GameObject.FindGameObjectWithTag("Player").GetComponent<CliffNikkohMovement>().isPlayer_onGround;
        }
        else
        {
            cliffGround_detector = GameObject.FindGameObjectWithTag("Player").GetComponent<CliffPepaMovement>().isPlayer_onGround;
        }
        Death_Detector();
        Collider_State();
    }
    void Start()
    {
        hitSound_allower = true;
        deathCooldown = 2;
        cliffCan_playerMove = true;
    }

    private void Death_Detector()
    {
        if(IscliffPlayer_death == true)
        {
            homeButton.SetActive(false);
            GameObject.FindGameObjectWithTag("Score_manager").GetComponent<CliffJumpScoreManager>().canEarn_points = false;
            cliffCan_playerMove = false;
            if(deathCooldown <= 0)
            {
                gameOver_activation = true;
            }
            else
            {
                deathCooldown -= Time.deltaTime;
            }
        }
    }

    private void Collider_State()
    {
        if(cliffGround_detector == false)
        {
            cliffGround_collider.enabled = false;
            cliffJumping_collider.enabled = true;
        }
        if(cliffGround_detector == true)
        {
            cliffGround_collider.enabled = true;
            cliffJumping_collider.enabled = false;
        }
    }

}
