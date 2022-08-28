using UnityEngine;
using poxynam.Player;
using System;
using System.Collections;

namespace poxynam
{
    public class Collectible : MonoBehaviour
    {
        [SerializeField]
        private PlayerData _data;

        [SerializeField]
        private SpriteRenderer _sprite;

        [SerializeField]
        private CircleCollider2D _coll;

        private AudioSource _source;

        [SerializeField]
        private AudioClip _collect;

        [SerializeField]
        private AudioClip _fail;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (_data == null)
                {
                    Debug.LogError("NO DATA", this);
                }
                else
                {
                    _sprite.enabled = false;
                    _coll.enabled = false;
                    _source.PlayOneShot(_collect);

                    StartCoroutine(CollectOrb(other));
                }
            }
        }

        private IEnumerator CollectOrb(Collider2D other)
        {
            yield return new WaitForSeconds(2f);

            if (other.GetComponent<PlayerController>().hasDied)
            {
                _source.PlayOneShot(_fail);
                _sprite.enabled = true;
                _coll.enabled = true;
            }
            else
            {
                _data.orbsCollected += 1;
                Destroy(this.gameObject);
            }
        }
    }
}
