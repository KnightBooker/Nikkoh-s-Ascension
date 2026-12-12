using UnityEngine;

public class CliffPLayerDeath : MonoBehaviour
{
    public bool IscliffPlayer_death;
    public bool gameOver_activation;
    public bool cliffCan_playerMove;
    private float deathCooldown;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Barrier")
        {
            IscliffPlayer_death = true;
        }
    }

    void Update()
    {
        Death_Detector();
    }
    void Start()
    {
        deathCooldown = 2;
        cliffCan_playerMove = true;
    }

    private void Death_Detector()
    {
        if(IscliffPlayer_death == true)
        {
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

}
