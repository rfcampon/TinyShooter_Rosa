using UnityEngine;
using TMPro;

public class ScoreBoardManager : MonoBehaviour
{
    //private int score;

    [SerializeField] TMP_Text scoreBoardText;  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //score = 0;
        scoreBoardText.text = GameSceneManager.Instance.points.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseScore(int amount)
    {
        GameSceneManager.Instance.points += amount;
        scoreBoardText.text = GameSceneManager.Instance.points.ToString();

        //Añadimos lo siguiente para conectar la puntuación con el controlador de objetivos y que aparezcan las plataformas
        LevelObjectivesController objectives = FindAnyObjectByType<LevelObjectivesController>(); //Buscamos un controlador de objetivos

        if(objectives != null) //Si se ha encontrado el objeto
        {
            objectives.CheckScore(); //Comprobamos objetivos
        }

    }
}
