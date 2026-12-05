using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace GTAKhan
{
    /// <summary>Small wrapper so scripts compile whichever input backend the project uses.</summary>
    public static class InputCompat
    {
        /// <summary>True on the frame the Android Back button (or Escape on desktop) is pressed.</summary>
        public static bool BackPressed()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Escape);
#elif ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return false;
#endif
        }
    }
}
