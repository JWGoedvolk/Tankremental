using NaughtyAttributes;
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
        [ShowNonSerializedField] private float _currentSpeed;
        [SerializeField] private float _maxForwardSpeed = 5f;

        [Foldout("Acceleration")][SerializeField] private float _acceleration = 1f;
        [Foldout("Acceleration")]
        [SerializeField, CurveRange(0f, 0f, 1f, 1f)]
        private AnimationCurve _accelerationCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        [Foldout("Acceleration")][SerializeField, Min(0.01f)] private float _accelerationCurveDuration = 1f;
        [Foldout("Acceleration")][ShowNonSerializedField] private float _accelerationElapsed;
        [Foldout("Acceleration")][ShowNonSerializedField] private bool _wasAccelerating;

        [Foldout("Decceleration")][SerializeField] private float _decceleration = 1f;
        [Foldout("Decceleration")]
        [SerializeField, CurveRange(0f, 0f, 1f, 1f)]
        private AnimationCurve _deccelerationCurve;
        [Foldout("Decceleration")][SerializeField, Min(0.01f)] private float _deccelerationCurveDuration = 1f;
        [Foldout("Decceleration")][ShowNonSerializedField] private float _deccelerationElapsed;

        [Foldout("Braking"), CurveRange(0f, 0f, 1f, 1f), SerializeField] private AnimationCurve _brakingCurve;
        [Foldout("Braking"), SerializeField] private float _braking = 10f;
        [Foldout("Braking"), SerializeField] private float _brakingCurveDuration;
        [Foldout("Braking"), ShowNonSerializedField] private float _brakingElapsed;
        [Foldout("Braking"), ShowNonSerializedField] private bool _isBraking;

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

        private void FixedUpdate()
        {
            _isBraking = Mathf.Abs(_moveDirection.magnitude) == 0f;
            float targetSpeed = _moveDirection.y * _maxForwardSpeed;

            float rate = 0f;
            float curveMultiplier;

            if (_isBraking)
            {
                _brakingElapsed += Time.fixedDeltaTime;
                float curveTime = Mathf.Clamp01(_brakingElapsed / _brakingCurveDuration);
                rate = _braking;
                curveMultiplier = _brakingCurve.Evaluate(curveTime);
            }
            else
            {
                _brakingElapsed = 0f;

                bool sameDirection =
                    Mathf.Approximately(_currentSpeed, 0f) // We are staanding still
                    || Mathf.Sign(targetSpeed) == Mathf.Sign(_currentSpeed); // both + or -

                bool isAccelerating =
                    Mathf.Abs(targetSpeed) > Mathf.Abs(_currentSpeed)
                    && sameDirection;

                if (isAccelerating != _wasAccelerating)
                {
                    _accelerationElapsed = 0f;
                    _deccelerationElapsed = 0f;
                    _wasAccelerating = isAccelerating;
                }

                if (isAccelerating)
                {
                    _accelerationElapsed += Time.deltaTime;

                    float curveTime = Mathf.Clamp01(_accelerationElapsed / _accelerationCurveDuration);

                    rate = _acceleration;
                    curveMultiplier = 1f;

                    if (_accelerationCurve != null && _accelerationCurve.length > 0)
                    {
                        curveMultiplier = _accelerationCurve.Evaluate(curveTime);
                    }
                }
                else
                {
                    _deccelerationElapsed += Time.deltaTime;

                    float curveTime = Mathf.Clamp01(_deccelerationElapsed / _deccelerationCurveDuration);

                    rate = _decceleration;
                    curveMultiplier = 1f;

                    if (_deccelerationCurve != null && _deccelerationCurve.length > 0)
                    {
                        curveMultiplier = _deccelerationCurve.Evaluate(curveTime);
                    }

                    curveMultiplier = Mathf.Max(curveMultiplier, 0.05f); // Keep decelerating if the curve hits 0
                }
            }

            _currentSpeed = Mathf.MoveTowards(
                _currentSpeed, 
                targetSpeed, 
                rate * curveMultiplier * Time.fixedDeltaTime);

            Vector3 forward = transform.forward;
            forward.y = 0f;

            if (forward.sqrMagnitude > 0f)
            {
                forward = forward.normalized;
            }

            Vector3 velocity = _rb.linearVelocity;
            velocity.x = forward.x * _currentSpeed;
            velocity.z = forward.z * _currentSpeed;

            _rb.linearVelocity = velocity;
        }

        public void OnMove(InputAction.CallbackContext ctx)
        {
            _moveDirection = ctx.ReadValue<Vector2>();
            Debug.Log($"{ctx.phase}: {ctx.ReadValue<Vector2>()}");
            //Debug.Log(_moveDirection);
        }
    }
}
