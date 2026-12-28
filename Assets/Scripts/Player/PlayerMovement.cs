using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        #region Variables

        private Rigidbody _rb;
        private Vector2 _moveDirection;
        
        
        [SerializeField] private PlayerInput _playerInput;
  #endregion

        private void OnEnable()
        {
            if (_rb == null)
            {
                _rb = GetComponent<Rigidbody>();
            }

            if (_playerInput == null)
            {
                _playerInput = GetComponent<PlayerInput>();
            }
        }

        public void OnMove(InputAction.CallbackContext ctx)
        {
            _moveDirection = ctx.ReadValue<Vector2>();
        }
    }
}
