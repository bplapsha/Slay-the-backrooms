using UnityEngine;

namespace Slap.Core
{
    /// <summary>
    /// Add this to Level_01 to auto-create a playable prototype setup.
    /// </summary>
    public class Level01RuntimeSetup : MonoBehaviour
    {
        private void Awake()
        {
            Level01Bootstrap.SetupIfNeeded();
        }
    }
}
