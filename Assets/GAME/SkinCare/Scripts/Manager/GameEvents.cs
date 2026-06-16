using SkinCare;
using System;
using UnityEngine.SceneManagement;

namespace GVS.Core.Observer {
    public partial class GameEvents {
        public static event Action<InputInteract> OnOutInput;

        public static void CallOnOutInput(InputInteract inputInteract) {
            OnOutInput?.Invoke(inputInteract);
        }

        static GameEvents() {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
            ResetAllEvents();
        }

        public static void ResetAllEvents() {
            OnOutInput = null;
        }
    }
}
