using UnityEngine;
using poxynam.Player;

namespace poxynam.Enemy
{
    public class FollowEnemyController : MonoBehaviour
    {
        protected GameObject _playerGo;

        protected float _velocity;

        [SerializeField]
        protected float _moveSpeed = 7f;

        [SerializeField]
        protected float _moveSpeedFast = 50f;

        [SerializeField]
        protected float _rotationSpeed = 1.5f;

        [SerializeField]
        protected bool _hasRotation;

        [SerializeField]
        protected Animator _anim;

        protected bool _isDying;

        protected virtual void Awake()
        {
            if (_playerGo == null)
            {
                _playerGo = GameObject.FindGameObjectWithTag("Player");
            }
        }

        protected virtual void Update()
        {
            if (_isDying)
                return;

            float distance = Vector2.Distance(
                this.transform.position,
                _playerGo.transform.position
            );

            if (distance >= 20 && distance < 60)
            {
                float currentSpeed = _velocity;
                _velocity = Mathf.Lerp(currentSpeed, _moveSpeedFast, 1f * Time.fixedDeltaTime);
            }
            else
            {
                float currentSpeed = _velocity;
                _velocity = Mathf.Lerp(currentSpeed, _moveSpeed, 1f * Time.fixedDeltaTime);
            }

            GameObject[] enemy = GameObject.FindGameObjectsWithTag("Enemy");

            if (enemy.Length > 1)
            {
                Destroy(enemy[0]);
            }
        }

        protected virtual void FixedUpdate()
        {
            if (_isDying)
                return;

            var dir = _playerGo.transform.position - transform.position;

            if (_hasRotation)
            {
                transform.up = Vector3.MoveTowards(
                    transform.up,
                    dir,
                    _rotationSpeed * Time.fixedDeltaTime
                );

                transform.position = Vector3.MoveTowards(
                    transform.position,
                    transform.position + transform.up,
                    _velocity * Time.fixedDeltaTime
                );
            }
            else
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    _playerGo.transform.position,
                    _velocity * Time.fixedDeltaTime
                );
            }
        }

        public virtual void Die()
        {
            _isDying = true;
        }
    }
}
