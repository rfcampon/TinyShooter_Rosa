using UnityEngine;
using System.Collections;

public class InstructionsController : MonoBehaviour
{
    [SerializeField] float _displayTime = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(HideInstructions());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator HideInstructions()
    {
        yield return new WaitForSeconds(_displayTime);
        gameObject.SetActive(false); //Desactivamos el panel una vez han pasado los segundos especificados
    }
}
