using UnityEngine;
using UnityEngine.Events;
using StoryCore.VR;

namespace StoryCore.Utils {
    public class TriggerOnPlayerEvents : MonoBehaviour {
        public UnityEvent OnEnter;
        public UnityEvent OnExit;

        private void OnTriggerEnter(Collider other) {
            Camera headsetCamera = other.GetComponent<Camera>();

            if (headsetCamera && headsetCamera == VRDeviceFinder.HeadsetCamera()) {
                OnEnter.Invoke();
            }
        }

        private void OnTriggerExit(Collider other) {
            Camera headsetCamera = other.GetComponent<Camera>();

            if (headsetCamera && headsetCamera == VRDeviceFinder.HeadsetCamera()) {
                OnExit.Invoke();
            }
        }
    }
}
