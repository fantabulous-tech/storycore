using CoreUtils;
using StoryCore.Utils;
using StoryCore.VR;
using UnityEngine;

namespace StoryCore {
    public class SpawnPoint : MonoBehaviour {
        [SerializeField] private bool m_UseHeadsetOffset = true;

        private bool m_Init;

        protected void Awake() {
            if (Globals.Exists) {
                Globals.CommandRecenter.GenericEvent += OnRecenter;
            } else {
                Globals.Ready += OnGlobalsReady;
            }
        }

        private void OnEnable() {
            CheckInit();
        }

        private void Update() {
            CheckInit();
        }

        private void OnDestroy() {
            if (!AppTracker.IsQuitting) {
                if (Globals.Exists) {
                    Globals.CommandRecenter.GenericEvent -= OnRecenter;
                }
                if (XRSetupManager.instance != null) {
                    XRSetupManager.instance.LoadedSetupChanged -= OnLoadedSetupChanged;
                }
            }
        }

        private void CheckInit() {
            if (m_Init || XRSetupManager.instance == null) {
                return;
            }

            if (XRSetupManager.instance.xrOrigin != null) {
                Teleport();
            }

            XRSetupManager.instance.LoadedSetupChanged += OnLoadedSetupChanged;
            m_Init = true;
        }

        private void OnGlobalsReady() {
            Globals.CommandRecenter.GenericEvent += OnRecenter;
        }

        private void OnRecenter() {
            if (Globals.RecenterTarget.Value == gameObject) {
                Teleport();
            }
        }

        private void OnLoadedSetupChanged(object sender, XRSetupChangeEventArgs e) {
            if (e.newOrigin != null) {
                Teleport();
            }
        }

        public void Teleport() {
            if (Globals.CurrentSpawnPoint != null) {
                Globals.CurrentSpawnPoint.Value = this;
            }
            VRUtils.Teleport(transform, m_UseHeadsetOffset, true);
        }
    }
}
