using UnityEngine;
using poxynam.Player;

namespace poxynam
{
    public class AbilityUnlock : MonoBehaviour
    {
        [SerializeField]
        private bool _longJumpUnlock;

        [SerializeField]
        private bool _dashUnlock;

        [SerializeField]
        private bool _doubleJumpUnlock;

        [SerializeField]
        private PlayerData _data;

        [SerializeField]
        private Animator _anim;

        [SerializeField]
        private AudioSource _source;

        [SerializeField]
        private AudioClip _collect;

        private void Start()
        {
            if (_longJumpUnlock)
            {
                _anim.Play("Longjump");
            }
            else if (_dashUnlock)
            {
                _anim.Play("Dash");
            }
            else if (_doubleJumpUnlock)
            {
                _anim.Play("Doublejump");
            }
            else
            {
                Debug.LogError("NO ABILITY", this);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (_data == null)
                {
                    Debug.LogError("NO DATA", this);
                }

                _source.PlayOneShot(_collect);

                if (_longJumpUnlock)
                {
                    _data.canLongJump = true;
                    Destroy(this.gameObject);
                }
                else if (_dashUnlock)
                {
                    _data.canDash = true;
                    Destroy(this.gameObject);
                }
                else if (_doubleJumpUnlock)
                {
                    _data.canDoubleJump = true;
                    Destroy(this.gameObject);
                }
                else
                {
                    Debug.LogError("NO ABILITY", this);
                }
            }
        }
    }
}
