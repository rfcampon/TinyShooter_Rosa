using UnityEngine;

public class GoldPicker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
        Debug.Log("Moneda recogida: " + gameObject.name);

            ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
            if(scoreBoardManager)
            {
                //Si la moneda es normal
                scoreBoardManager.IncreaseScore(1);
            }
            Destroy(this.gameObject);
        }
    }
}
