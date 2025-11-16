using UnityEngine;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 3 migration
public class SDK_InputSimulator : MonoBehaviour
{
    public enum Hand
    {
        None,
        Left,
        Right
    }

    public bool lockMouseToView = false;
    public float playerMoveMultiplier = 1f;
    public Hand hand = Hand.None;

    // IsHand property - returns true if this is a hand simulator (not None)
    public bool IsHand => hand != Hand.None;

    private void Awake()
    {
        Debug.LogWarning("SDK_InputSimulator stub is active. This should be migrated to XR Simulator or removed.");
    }

    public bool KeyPressedUp(KeyCode key)
    {
        return false;
    }

    public bool KeyPressedDown(KeyCode key)
    {
        return false;
    }

    public bool KeyPressedForward()
    {
        return false;
    }

    public bool KeyPressedBackward()
    {
        return false;
    }

    public bool KeyPressedLeft()
    {
        return false;
    }

    public bool KeyPressedRight()
    {
        return false;
    }
}

// Also add to VRTK namespace for compatibility
namespace VRTK
{
    public class SDK_InputSimulator : MonoBehaviour
    {
        public enum Hand
        {
            None,
            Left,
            Right
        }

        public bool lockMouseToView = false;
        public float playerMoveMultiplier = 1f;
        public Hand hand = Hand.None;

        // IsHand property - returns true if this is a hand simulator (not None)
        public bool IsHand => hand != Hand.None;

        private void Awake()
        {
            Debug.LogWarning("VRTK.SDK_InputSimulator stub is active. This should be migrated to XR Simulator or removed.");
        }

        public bool KeyPressedUp(KeyCode key)
        {
            return false;
        }

        public bool KeyPressedDown(KeyCode key)
        {
            return false;
        }

        public bool KeyPressedForward()
        {
            return false;
        }

        public bool KeyPressedBackward()
        {
            return false;
        }

        public bool KeyPressedLeft()
        {
            return false;
        }

        public bool KeyPressedRight()
        {
            return false;
        }
    }
}
