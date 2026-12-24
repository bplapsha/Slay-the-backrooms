using UnityEngine;

namespace Slap.Core
{
    /// <summary>
    /// Cursor helpers for menu/gameplay switches. All methods are UnityEvent-friendly.
    /// </summary>
    public class CursorController : MonoBehaviour
    {
        public void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void ConfineCursor()
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }

        public void SetCursorVisible(bool visible)
        {
            Cursor.visible = visible;
        }
    }
}
