using UnityEngine;

namespace poxynam.Player
{
    [CreateAssetMenu(fileName = "newPlayerData", menuName = "Data/Player Data")]
    public class PlayerData : ScriptableObject
    {
        [Header("Movement")]
        public bool canMove = true;

        public float moveSpeed;
        public float acceleration;
        public float airAcceleration;

        public float velocitySmoothing;

        [Header("Jump")]
        public float gravity;
        public float maxJumpVelocity;
        public float minJumpVelocity;

        public float maxJumpHeight = 3f;
        public float minJumpHeight = 0.5f;
        public float timeToJumpApex = 0.3f;

        public bool canJump;

        [Header("Unlocks")]
        public bool canLongJump;
        public bool canDash;
        public bool canDoubleJump;

        public int orbsCollected = 0;
    }
}
