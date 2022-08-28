using UnityEngine;
using Cinemachine;
using poxynam.Player;
using System.Collections;
using UnityEngine.SceneManagement;

namespace poxynam
{
    public class EndGame : MonoBehaviour
    {
        private PolygonCollider2D _coll;
        private GameObject _cam;

        private CinemachineConfiner _confiner;

        [SerializeField]
        private GameObject _crossfade;

        private void OnEnable()
        {
            _coll = GetComponent<PolygonCollider2D>();
        }

        private void Awake()
        {
            _cam = GameObject.FindGameObjectWithTag("MainCamera");

            if (_cam != null)
                _confiner = _cam.GetComponent<CinemachineConfiner>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _confiner.m_BoundingShape2D = _coll;

                other.GetComponent<PlayerController>().canDie = false;

                LoadGame();
            }
        }

        private void LoadGame()
        {
            StartCoroutine(LoadScene());
            _crossfade.GetComponent<Animator>().Play("CrossfadeStart");
        }

        private IEnumerator LoadScene()
        {
            yield return new WaitForSeconds(3f);
            SceneManager.LoadScene(2);
        }
    }
}
