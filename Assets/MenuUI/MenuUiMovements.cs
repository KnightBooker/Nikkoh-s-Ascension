using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MenuUiMovements : MonoBehaviour
{
    public GameObject left_cloud;
    public GameObject right_cloud;
    public Transform cloud_parent;
    public Image thing_that_spins;
    public float spinning_speed = 1;
    public float cooldown_ = 0;
    public float cooldown_quickness = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;
        Screen.orientation = ScreenOrientation.Portrait;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        thing_that_spins.transform.Rotate(new Vector3(0, 0, Time.deltaTime * spinning_speed));
        Cooldown_spawner();
    }

    private void Cooldown_spawner()
    {
        if(cooldown_ <= 0)
        {
            Cloud_spawner();
            cooldown_ += cooldown_quickness;
        }
        else
        {
            cooldown_ -= Time.deltaTime;
        }
    }

    void Cloud_spawner()
    {
        if(Random.Range(1, 3) == 1)
        {
            Instantiate(left_cloud, new Vector3(-860, Random.Range(-372, 1100), 0), Quaternion.identity, cloud_parent);
        }

        else
        {
            Instantiate(right_cloud, new Vector3(1650, Random.Range(-372, 1100), 0), Quaternion.identity, cloud_parent);
        }
    }

    public void Play_Button()
    {
        SceneManager.LoadScene("MinigameSelector");
    }

    public void Quit_Button()
    {
        Application.Quit();
    }
}
