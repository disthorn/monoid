using UnityEngine;
using Cinemachine;
using poxynam.Player;
using poxynam.Enemy;
using System.Collections;
using System.Collections.Generic;

namespace poxynam
{
    public class PlayerEntry : MonoBehaviour
    {
        private PolygonCollider2D _coll;
        private GameObject _cam;

        private CinemachineConfiner _confiner;

        private Transform _spawnpoint;

        [SerializeField]
        private Vector2 _localSpawnpoint;
        private Vector2 _globalSpawnpoint;

        [SerializeField]
        private GameObject _enemyPrefab;

        [SerializeField]
        private bool _spawnEnemy;

        [SerializeField]
        private GameObject _enemy;

        [SerializeField]
        private bool _spawnEnemyAbove;

        [SerializeField]
        private bool _spawnEnemyRight;

        private Vector2 _enemySpawnPoint;

        [SerializeField]
        private bool _playerInRoom;

        private void OnEnable()
        {
            _coll = GetComponent<PolygonCollider2D>();

            if (_spawnEnemyRight)
            {
                _enemySpawnPoint = new Vector2(40, _enemySpawnPoint.y);
            }
            else
            {
                _enemySpawnPoint = new Vector2(-40, _enemySpawnPoint.y);
            }

            if (_spawnEnemyAbove)
            {
                _enemySpawnPoint = new Vector2(_enemySpawnPoint.x, 40);
            }
            else
            {
                _enemySpawnPoint = new Vector2(_enemySpawnPoint.x, -40);
            }
        }

        private void Awake()
        {
            _cam = GameObject.FindGameObjectWithTag("MainCamera");

            if (_cam != null)
                _confiner = _cam.GetComponent<CinemachineConfiner>();
        }

        private void Start()
        {
            _globalSpawnpoint = _localSpawnpoint + (Vector2)transform.position;
        }

        private void Update()
        {
            if (_enemy != null && !_playerInRoom)
            {
                Destroy(_enemy);
                _enemy = null;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _confiner.m_BoundingShape2D = _coll;

                other.GetComponent<PlayerController>().spawnpoint = _globalSpawnpoint;
                other.GetComponent<PlayerController>().canDie = false;
                StartCoroutine(PlayerCanDie(other));

                _playerInRoom = true;

                if (_spawnEnemy && _enemyPrefab != null && _enemy == null)
                {
                    StartCoroutine(InstantiateEnemy());
                }
            }
        }

        private IEnumerator PlayerCanDie(Collider2D other)
        {
            yield return new WaitForSeconds(0.5f);
            other.GetComponent<PlayerController>().canDie = true;
        }

        private IEnumerator InstantiateEnemy()
        {
            yield return new WaitForSeconds(1f);

            _enemy = Instantiate(
                _enemyPrefab,
                _localSpawnpoint + (Vector2)transform.position + _enemySpawnPoint,
                new Quaternion(0, 0, 0, 0)
            );
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (_confiner.m_BoundingShape2D != _coll)
                    _confiner.m_BoundingShape2D = _coll;

                _playerInRoom = true;

                if (other.GetComponent<PlayerController>().isDying && _spawnEnemy && _enemy != null)
                {
                    StartCoroutine(RespawnEnemy(other));
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _confiner.m_BoundingShape2D = null;

                _playerInRoom = false;

                if (_spawnEnemy && _enemy != null)
                {
                    Destroy(_enemy);
                    _enemy = null;
                }
            }
        }

        private IEnumerator RespawnEnemy(Collider2D other)
        {
            _enemy.GetComponent<FollowEnemyController>().Die();
            Destroy(_enemy, 0.45f);

            yield return new WaitForSeconds(0.55f);
            _enemy = null;

            if (_enemy == null)
                StartCoroutine(InstantiateEnemy());
        }

        void OnDrawGizmos()
        {
            if (_localSpawnpoint != Vector2.zero)
            {
                Gizmos.color = Color.red;
                float size = .3f;

                Gizmos.DrawLine(
                    (_localSpawnpoint + (Vector2)transform.position) - Vector2.up * size,
                    (_localSpawnpoint + (Vector2)transform.position) + Vector2.up * size
                );
                Gizmos.DrawLine(
                    (_localSpawnpoint + (Vector2)transform.position) - Vector2.left * size,
                    (_localSpawnpoint + (Vector2)transform.position) + Vector2.left * size
                );
            }
        }
    }
}
