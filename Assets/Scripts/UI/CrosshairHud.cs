using Slap.Player;
using UnityEngine;

namespace Slap.UI
{
    /// <summary>
    /// Very simple crosshair for keyboard/mouse playtesting.
    /// </summary>
    public class CrosshairHud : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private float size = 8f;
        [SerializeField] private float aimSize = 5f;
        [SerializeField] private float thickness = 2f;

        private void Awake()
        {
            if (inputReader == null)
            {
                inputReader = FindFirstObjectByType<PlayerInputReader>();
            }
        }

        private void OnGUI()
        {
            if (inputReader == null)
            {
                inputReader = FindFirstObjectByType<PlayerInputReader>();
            }

            float currentSize = inputReader != null && inputReader.AimHeld ? aimSize : size;
            float x = (Screen.width - thickness) * 0.5f;
            float y = (Screen.height - thickness) * 0.5f;

            Color old = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(x - currentSize, y, currentSize * 2f + thickness, thickness), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(x, y - currentSize, thickness, currentSize * 2f + thickness), Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
