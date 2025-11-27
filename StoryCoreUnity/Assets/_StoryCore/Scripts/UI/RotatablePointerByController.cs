using CoreUtils;
using StoryCore.Utils;
using StoryCore.VR;
using UnityEngine;

namespace StoryCore {
    public class RotatablePointerByController : MonoBehaviour {
        [SerializeField] private float m_Magnification = 2;

        private VRPointerCursor m_Cursor;
        private Transform m_Pointer;

        // TODO: Pointer system deferred - pointer transform access not yet implemented
        // private Transform Pointer => UnityUtils.GetOrSet(ref m_Pointer, () => m_Cursor.Pointer ? m_Cursor.Pointer.transform : null);
        private Transform Pointer => null;

        private void Start() {
            m_Cursor = GetComponentInParent<VRPointerCursor>();
        }

        private void Update() {
            if (Pointer) {
                Vector3 eulerAngles = Pointer.eulerAngles;
                float rotation = eulerAngles.y - eulerAngles.z*m_Magnification;
                transform.rotation = Quaternion.Euler(0, rotation, 0);
            }
        }
    }
}
