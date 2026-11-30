
using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject _enemyPrefab;
    [SerializeField] float _spawnRate;
    [SerializeField] int _maxEnemies;

    private int _enemiesSpawned;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (_enemiesSpawned < _maxEnemies)
        {
            yield return new WaitForSeconds(_spawnRate);

            Instantiate(_enemyPrefab, transform.position, transform.rotation);

            _enemiesSpawned++;
        }
    }
}

