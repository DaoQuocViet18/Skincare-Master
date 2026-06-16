using UnityEngine;

namespace SkinCare {
    public class SoiEraser : MonoBehaviour {
        [SerializeField] private InputInteract inputInteract;

        public InputInteract InputInteract => inputInteract;

        private void OnTriggerEnter2D(Collider2D other) {
            SoiObj soiObj = other.GetComponent<SoiObj>();

            if (soiObj != null) {
                soiObj.Remove();
            }
        }
    }
}