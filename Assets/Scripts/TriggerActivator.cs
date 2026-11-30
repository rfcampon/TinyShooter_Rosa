using UnityEngine;

public class TriggerActivator : MonoBehaviour
{
    [SerializeField] DroppyFloor _floor; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //MÉTODO PARA QUE SE DETECTE EL TRIGGER
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            if(_floor) StartCoroutine(_floor.Activate()); //El método es una corutina para poder esperar un tiempo
        }
        Debug.Log("Floor is falling!");
    }
}
