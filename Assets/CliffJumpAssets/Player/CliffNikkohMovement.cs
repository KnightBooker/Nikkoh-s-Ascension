using UnityEngine;

public class CliffNikkohMovement : MonoBehaviour
{
    public Animator nikkohAnims;
    public int groundDetector;
    public bool canPlayer_move;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        canPlayer_move = GameObject.FindGameObjectWithTag("DeathCollider").GetComponent<CliffPLayerDeath>().cliffCan_playerMove;
        if (Input.GetKeyDown(KeyCode.Space) && groundDetector != 0 && canPlayer_move == true || Input.GetMouseButtonDown(0) && groundDetector != 0 && canPlayer_move == true)
        {
            groundDetector -= 1;
            nikkohAnims.Play("nikkohSkate_jumping", -1, 0f);
            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 15);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Barrier")
        {
                nikkohAnims.Play("nikkohSkate_idle", -1, 0f);
            groundDetector = 2;
        }
    }
}
