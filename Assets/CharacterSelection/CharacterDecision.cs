using UnityEngine;

public class CharacterDescision : MonoBehaviour
{
    public static CharacterDescision trueDecision;
    public bool isPlayer_pepa;
    public bool isPlayer_nikkoh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Awake()
    {
        if(trueDecision != null && trueDecision != this.gameObject)
        {
            Destroy(this.gameObject);
        }
        else
        {
            trueDecision = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

}
