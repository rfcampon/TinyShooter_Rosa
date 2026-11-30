using UnityEngine;

public class GateCollisionController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

     //METODO PARA DETECTAR COLISION CON LA PUERTA FINAL Y AVANZAR AL SIGUIENTE NIVEL
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            LevelController levelController = FindAnyObjectByType<LevelController>();

            //Si hay un levelController
            if(levelController)
            {

                Debug.Log("LevelController encontrado");

                //Si la puerta es una de transicion entre niveles
                if(this.gameObject.tag == "nextDoor")
                {
                    Debug.Log("Cargando siguiente nivel");

                    levelController.LoadNextLevel();
                }

                //Si la puerta es la meta final
                if(this.gameObject.tag == "goalDoor")
                {
                    Debug.Log("Finalizando juego");

                    levelController.FinishGame();
                }
                 else
                    {
                        Debug.LogError("No se encuentra LevelController");
                    }
            }
        }
    }
}
