using UnityEngine;
//using System.Numerics;
using UnityEngine.AI;
using System.Collections;

public class EnemyNavigator : MonoBehaviour
{
    private NavMeshAgent _navMeshAgent;
    private PlayerInputController _player;
    public float _fireRate;
    public GameObject _rocketPrefab;
    public Transform _rocketSpawnPoint;
    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
    } //El _ es por convención de nomenclatura

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = FindAnyObjectByType<PlayerInputController>(); //Me puedo traer cualquier objeto desde
        // cualquier código usando un script que ese objeto tenga asignado y lo identifique unívocamente.
        if(_player) _navMeshAgent.SetDestination(_player.transform.position);
        StartCoroutine(FireRoutine()); //Dispara Corutina que llama a FireRoutine(). Es una rutina que se ejecuta en paralelo.
        //Esto hace que si este hilo paralelo esté pausado (no esta disparando), el resto del juego sigue su curso.
    }

    // Update is called once per frame
    void Update()
    {
        if(_player) _navMeshAgent.SetDestination(_player.transform.position);
        this.transform.LookAt(_player.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Destroy(this.gameObject);
        }
    }

    IEnumerator FireRoutine()
    {
        while(_player)
        {
            yield return new WaitForSeconds(_fireRate); // Pausar esta corutina durante unos segundos (yield fuerza a esperar)
            RocketMover newProjectile = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, this.transform.rotation).GetComponent<RocketMover>();
            newProjectile.transform.LookAt(new Vector3(_player.transform.position.x, this.transform.position.y, _player.transform.position.z));
        }
    }
}
