using CoreUtils;
using IngameDebugConsole;
using StoryCore.Utils;
using UnityEngine;
using StoryCore.VR;

namespace StoryCore.Commands {
    public class HeadsetFade : Singleton<HeadsetFade> {
        [SerializeField] private float m_Duration = 1;

        private VRHeadsetFade m_Fader;

        private VRHeadsetFade Fader => UnityUtils.GetOrSet(ref m_Fader, this.GetOrAddComponent<VRHeadsetFade>);
        public static float Duration => Exists ? Instance.m_Duration : 0;

        private void Start() {
            m_Fader = this.GetOrAddComponent<VRHeadsetFade>();
            FadeIn();
        }

        [ConsoleMethod("fadeDuration", "fadeDuration <duration> - Sets the duration of fade in/out.")]
        private static void SetFadeDuration(float duration) {
            if (Exists) {
                Instance.m_Duration = duration;
            } else {
                Debug.LogWarning("Couldn't find HeadsetFade instance.");
            }
        }

        public static DelaySequence FadeOut() {
            if (!Exists) {
                Debug.LogWarning("Couldn't find HeadsetFade instance.");
                return DelaySequence.Empty;
            }

            VRHeadsetFade.Fade(Color.black, Instance.m_Duration);
            return Delay.Until(() => !Exists || Instance && VRHeadsetFade.IsFaded(), Instance);
        }

        public static DelaySequence FadeIn() {
            if (!Exists) {
                Debug.LogWarning("Couldn't find HeadsetFade instance.");
                return DelaySequence.Empty;
            }

            VRHeadsetFade.Fade(Color.clear, Instance.m_Duration);
            return Delay.Until(() => Instance && !VRHeadsetFade.IsFaded(), Instance);
        }
    }
}
