using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    //Variables para moverse y saltar
    [SerializeField] Vector2 move;
    bool jump; 
    public Rigidbody rb;

    public float ThrustForce;

    float directionX;
    float directionZ;
    bool isGrounded;

    //Variables para atacar
    bool _isAttack;
    Vector2 mousePos;
    RaycastHit _hitMouse;
    [SerializeField] LayerMask _clickableLayers;
    Vector3 _lookAtPos;
    public GameObject _rocketPrefab;
    public Transform _fireStartPos;
    public float _timeBetweenFire; //Tiempo que tiene que transcurrir entre una bala y la siguiente
    private float _timeLastFire; //Tiempo en el que se disparó la última bala

    [SerializeField]  [Range(0f,5f)] public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponentInChildren<Rigidbody>(); //Llamamos a este metodo cuando el componente esta en objeto anidado en mi objeto.
    }

    // Update is called once per frame
    void Update()
    {
        if(jump)
        {
            Jump();
        }

        Move(); //Llamo aquí al método Move(). Como Update() es un callback, Unity lo llamará

        //Para que el jugador dispare
        if (_isAttack && (Time.time - _timeLastFire) >= _timeBetweenFire) //Si se ha pulsado el ratón y la resta del tiempo de ahora menos el de la última bala es mayor que la cadencia de disparo
        {
            //yield return new WaitForSeconds(_fireRatePlayer); //Para queel jugador no vomite NO ME DEJA
            Fire(); //True o False si el botón está pulsado o no
            _timeLastFire = Time.time; //Guardamos en tiempo de este momento (en este caso cuando se disparó la bala)
            
        }

        UpdateMousePosInWorld(); //Actualizamos posición del ratón
    }

    //MÉTODO QUE HACE LO QUE CORRESPONDA CON LOS VALORES DEL WASD
    private void Move() //Funcionalidad que llamo yo, no unity
    {
        directionX = move.x;
        directionZ = move.y;

        transform.Translate(directionX * speed * Time.deltaTime, 0, directionZ * Time.deltaTime * speed);
    }

    //MÉTODO PARA RECIBIR VALORES CUANDO PULSAMOS WASD (solo hace esto, recibir valores)
    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();

    }

    //MÉTODOS PARA QUE EL JUGADOR SALTE (LAS VECES QUE QUIERA)
    private void Jump()
    {
        jump = false;
        Debug.Log("Jumping!");

        if (!isGrounded) return; //Si no está tocando el suelo, salimos de la función para no saltar

        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
    }

    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }
    
    //MÉTODOS PARA QUE EL JUGADOR SALTE (SÓLO SI ESTÁ TOCANDO EL SUELO)
    private void OnTriggerEnter(Collider other)
    {
         Debug.Log("Trigger detectado: " + other.name + " | Tag: " + other.gameObject.tag);

        if(other.gameObject.tag == "Ground") //Para que solo detecte la colisión contra 
        {                                    //un objeto etiquetado como "Ground"
            Debug.Log("Ground Trigger!");
            isGrounded = true;
        } 
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Ground")
        {
            isGrounded = false;    
        }
    }

    //FUNCIONES PARA DISPARAR PROYECTILES
    public void OnAttack(InputValue value)
    {
        _isAttack = value.isPressed; // True o false si el botón está pulsado o no.
    }
    public void OnMouseMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        mousePos = input; // Guardamos la posición del mouse en coordenadas de pantalla en un Vector 2D
        UpdateMousePosInWorld(); // Hay que convertir las coordenadas de pantalla (en 2D, X e Y), a coordenadas 3D (X, Y, Z) del mundo.
    }
    private void UpdateMousePosInWorld()
    {
        Ray ray = Camera.main.ScreenPointToRay(mousePos); //Siempre que haya mas de una cámara en la escena habrá una que es la principal (por eso Camera.main). Ahora tenemos solo 1.
        Physics.Raycast(ray, out _hitMouse, 1000, _clickableLayers);
        _lookAtPos = new Vector3(_hitMouse.point.x, this.transform.position.y, _hitMouse.point.z);
    }

    //MÉTODO PARA QUE EL JUGADOR DISPARE
    private void Fire()
    {
        RocketMover newProjectile = Instantiate(_rocketPrefab, _fireStartPos.position, this.transform.rotation).GetComponent<RocketMover>();
        newProjectile.transform.LookAt(_lookAtPos);
    }
}
