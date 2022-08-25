using UnityEngine;
using poxynam.Player;

namespace poxynam.Enemy
{
    public class FollowEnemyController : MonoBehaviour
    {
        private GameObject _playerGo;

        [SerializeField]
        private int _speed;

        private void Awake()
        {
            if (_playerGo == null)
            {
                _playerGo = GameObject.FindGameObjectWithTag("Player");
            }
        }

        private void FixedUpdate()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _playerGo.transform.position,
                _speed * Time.fixedDeltaTime
            );
        }
    }
}
