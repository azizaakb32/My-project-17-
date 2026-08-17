using System.Collections;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace code.Scripts
{
    public class EnemySpawner : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        [Header("References")] 
        [SerializeField] private GameObject[] enemyPrefabs;
    
        [Header("Attributes")] 
        [SerializeField] private int baseEnemies = 8;
        [SerializeField] private float enemiesPerSecond = 0.5f;
        [SerializeField] private float timeBetweenWaves = 5f;
        [SerializeField] private float  difficultyScalingFactor = 0.75f;
        [SerializeField] private float enemiesPerSecondCap = 15f;
        [SerializeField] private float maxWavesOnLevel = 3;
        [SerializeField] private string nextSceneName;

        [Header("Events")]
        public static UnityEvent OnEnemyDestroy = new UnityEvent();
    
        private int _currentWave = 1;
        private float _timeSinceLastSpawn;
        private int _enemiesAlive;
        private int _enemiesLeftToSpawn;
        private float _eps;
        private bool _isSpawning;

        private void Awake()
        {
            OnEnemyDestroy.AddListener(EnemyDestroyed);
        }

        private void Start()
        {
            StartCoroutine(StartWave());
        }

        private void Update()
        {
            if (!_isSpawning) return;
        
            _timeSinceLastSpawn += Time.deltaTime;

            if (_timeSinceLastSpawn >= (1f / _eps) && _enemiesLeftToSpawn > 0)
            {
                SpawnEnemy();
                _enemiesLeftToSpawn--;
                _enemiesAlive++;
                _timeSinceLastSpawn = 0f;
            }

            if (_enemiesAlive == 0 && _enemiesLeftToSpawn == 0)
            {
                EndWave();
            }
        }

        private void EnemyDestroyed()
        {
            _enemiesAlive--;
        }

        private IEnumerator StartWave()
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            if (_currentWave > maxWavesOnLevel)
            {
                SceneManager.LoadScene(nextSceneName);
                yield break;
            }
            _isSpawning = true;
            _enemiesLeftToSpawn = EnemiesPerWave();
            _eps = EnemiesPerSecond();
        }

        private void EndWave()
        {
            _isSpawning = false;
            _timeSinceLastSpawn = 0f;
            _currentWave++;
            StartCoroutine(StartWave());
        }

        private void SpawnEnemy()
        {
            int index = Random.Range(0, enemyPrefabs.Length);
            GameObject prefabsToSpawn = enemyPrefabs[index];
            Instantiate(prefabsToSpawn, LevelManeger.main.startPoint.position, Quaternion.identity);
        }


        private int EnemiesPerWave()
        {
            return Mathf.RoundToInt(baseEnemies * Mathf.Pow(_currentWave, difficultyScalingFactor));
        }
        
        private float EnemiesPerSecond()
        {
            return Mathf.Clamp(enemiesPerSecond * Mathf.Pow(_currentWave, difficultyScalingFactor), 0f, enemiesPerSecondCap);
        }
    }
}



