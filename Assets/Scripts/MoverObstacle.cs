using UnityEngine;

public class MoverObstacle : MonoBehaviour
{
    [SerializeField] [Range (-5f, 5f)] float amplitude;//Rango en el que se movera el obstaculo
    [SerializeField] float final_frequency;
    [SerializeField] bool _verticalMove = true; //Variable que indica tipo de movimiento
    Vector3 startPos;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.localPosition; //Posicion inicial unity
    }

    // Update is called once per frame
    void Update()
    {
        //Movimiento en vertical
        if(_verticalMove)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * final_frequency) * amplitude;
            transform.localPosition = new Vector3(startPos.x, newY, startPos.z);
        }
        else //Movimiento horizontal
        {
            float newX = startPos.x + Mathf.Sin(Time.time * final_frequency) * amplitude;
            transform.localPosition = new Vector3(newX, startPos.y, startPos.z);
        }
        
    }
}

