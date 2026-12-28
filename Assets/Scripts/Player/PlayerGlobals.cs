using NaughtyAttributes;
using UnityEngine;

namespace Player
{
    public class PlayerGlobals : MonoBehaviour
    {
        #region Variables
        public static PlayerGlobals Instance;

        [Foldout("Movement")] 
        [SerializeField] private Vector2 _moveSpeed;

        #region Getters And Setters
        public Vector2 MoveSpeed { get { return _moveSpeed; } }
        #endregion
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
