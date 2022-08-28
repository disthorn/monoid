using UnityEngine;
using poxynam.Player;

namespace poxynam
{
    public class DeathTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                other.gameObject.GetComponent<PlayerController>().Die();
            }
        }
    }
}
