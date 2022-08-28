using UnityEngine;

namespace poxynam.Enemy
{
    public class Enemy1 : FollowEnemyController
    {
        public override void Die()
        {
            _anim.Play("Enemy1Death");
        }
    }
}
