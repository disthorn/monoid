using UnityEngine;
using TMPro;
using poxynam.Player;

namespace poxynam
{
    public class Counter : MonoBehaviour
    {
        public int maxCollectibles = 7;
        public PlayerData data;
        public TMP_Text text;

        void Start()
        {
            text.SetText("Collected " + data.orbsCollected + "/" + maxCollectibles + " Orbs");
        }
    }
}
