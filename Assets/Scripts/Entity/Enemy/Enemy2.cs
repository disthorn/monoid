using UnityEngine;

namespace poxynam.Enemy
{
    public class Enemy2 : FollowEnemyController
    {
        public override void Die()
        {
            _anim.Play("Enemy2Death");
        }
    }
}
