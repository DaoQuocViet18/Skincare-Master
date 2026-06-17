using System.Collections;
using UnityEngine;

namespace SkinCare {
    public class LevelManager : MonoBehaviour {
        [SerializeField] private LevelInfo levelInfo;

        [SerializeField] private ASkinPart[] skinParts;

        public LevelInfo LevelInfo => levelInfo;

        private int currentIndex;

        private void Start() {
            for (int i = 0; i < skinParts.Length; i++) {
                skinParts[i].gameObject.SetActive(false);
                skinParts[i].OnDone += NextPart;
            }

            if (skinParts.Length > 0) {
                skinParts[0].gameObject.SetActive(true);
            }
        }

        private void NextPart() {
            //skinParts[currentIndex].gameObject.SetActive(false);

            currentIndex++;

            if (currentIndex >= skinParts.Length) {
                Debug.Log("LEVEL COMPLETE");
                return;
            }

            skinParts[currentIndex].gameObject.SetActive(true);
        }

    }
}