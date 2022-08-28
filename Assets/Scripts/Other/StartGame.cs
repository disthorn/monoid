using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace poxynam
{
    public class StartGame : MonoBehaviour
    {
        [SerializeField]
        private GameObject _crossfade;

        public void LoadGame()
        {
            StartCoroutine(LoadScene());
            _crossfade.GetComponent<Animator>().Play("CrossfadeStart");
        }

        private IEnumerator LoadScene()
        {
            yield return new WaitForSeconds(3f);
            SceneManager.LoadScene(1);
        }
    }
}
