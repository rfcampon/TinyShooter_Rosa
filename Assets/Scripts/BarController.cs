/*using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    private Slider _bar;
    public float _maxValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _bar = GetComponentInChildren<Slider>(); //Obtenemos el slideBar del enemigo
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateBar(float points)
    {
        _bar.value = points / _maxValue;
    }
}*/


using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    private Slider _bar;
    public float _maxValue;

    void Awake()
    {
        _bar = GetComponentInChildren<Slider>();

        Debug.Log("Objeto: " + gameObject.name);
        Debug.Log("¿Tiene Slider?: " + (_bar != null));

        if (_bar == null)
        {
            Debug.LogError("No hay Slider en este mismo objeto.");
        }
    }

    public void UpdateBar(float points)
    {
        if (_bar == null)
        {
            Debug.LogError("La referencia _bar sigue siendo null.");
            return;
        }

        _bar.value = points / _maxValue;
    }
}

