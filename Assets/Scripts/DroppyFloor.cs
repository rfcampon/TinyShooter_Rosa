using UnityEngine;
using System.Collections;

public class DroppyFloor : MonoBehaviour
{
    Rigidbody _floorRb; //Para obtener el rigidbody del suelo
    [SerializeField] float _waitTime = 3f; //Tiempo que tarda en caerse el suelo/plataforma

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _floorRb = GetComponent<Rigidbody>(); //Obtenermos el rigidbody del objeto
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //MÉTODO PARA QUE EL OBJETO SE CAIGA (debe ser una corutina de tipo IEnumerator para poder usar yield)
    public IEnumerator Activate()
    {
        yield return new WaitForSeconds(_waitTime); //Esperamos los segundos que nos indique waitTime
        _floorRb.useGravity = true; //Activamos la gravedad
        _floorRb.isKinematic = false; //Desactivamos isKinematic, para que le puedan afectar las fuerzas físicas al objeto
    }
}
