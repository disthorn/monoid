using UnityEngine;

namespace poxynam
{
    public class PlayerEntry : MonoBehaviour
    {
        [SerializeField]
        private GameObject _cam;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _cam.SetActive(true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _cam.SetActive(false);
            }
        }
    }
}
