using NaughtyAttributes;
using UnityEngine;

namespace Player
{
    public class PlayerGlobals : MonoBehaviour
    {
        #region Variables
        public static PlayerGlobals Instance;

        [Foldout("Movement")] private Vector2 _moveSpeed;
        #endregion
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }
    }
}
