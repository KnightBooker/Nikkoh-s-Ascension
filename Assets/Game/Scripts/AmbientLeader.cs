using UnityEngine;

public class AmbientLeader : MonoBehaviour
{
    public float clouds_cooldown;
    public float balloon_cooldown;
    public GameObject left_cloud_prefab;
    public GameObject right_cloud_prefab;
    public GameObject right_balloon_prefab;
    public GameObject left_balloon_prefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        clouds_cooldown = 0;
        balloon_cooldown = 0;
    }

    // Update is called once per frame
    void Update()
    {
        Cooldown_cloud_spawner();
        Balloon_cooldown_spawner();
    }

    private void Cooldown_cloud_spawner()
    {
        if(clouds_cooldown <= 0)
        {
            Cloud_background_spawner();
        }
        else
        {
            clouds_cooldown -= Time.deltaTime;
        }
    }

    private void Cloud_background_spawner()
    {
        if(Random.Range(1, 3) == 1)
        {
            Instantiate(left_cloud_prefab, new Vector3(-4.14f, Random.Range(-3.83f, 4.25f), 0), Quaternion.identity);
            clouds_cooldown += 10;
        }
        else
        {
            Instantiate(right_cloud_prefab, new Vector3(5.21f, Random.Range(-4.35f, 4.48f), 0), Quaternion.identity);
            clouds_cooldown += 10;
        }
    }

    private void Balloon_background_spawner()
    {
        if(Random.Range(1, 3) == 1)
        {
            Instantiate(left_balloon_prefab, new Vector3(-5, Random.Range(1.04f, 2.95f), 0), Quaternion.identity);
            balloon_cooldown += 45;
        }
        else
        {
            Instantiate(right_balloon_prefab, new Vector3(5, Random.Range(1.04f, 2.95f), 0), Quaternion.identity);
            balloon_cooldown += 45;
        }
    }

    private void Balloon_cooldown_spawner()
    {
        if(balloon_cooldown <= 0)
        {
            Balloon_background_spawner();
        }
        else
        {
            balloon_cooldown -= Time.deltaTime;
        }
    }
}
