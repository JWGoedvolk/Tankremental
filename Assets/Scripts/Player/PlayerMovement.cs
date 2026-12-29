using System.Collections.Generic;
using Items;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
	public class PlayerMovement : MonoBehaviour, IItemEquipable
	{
        #region Variables

		private Rigidbody _rb;
		private Vector2 _moveDirection;
		[ShowNonSerializedField] private float _currentSpeed;
		
		[Foldout("Speeds"), SerializeField] private float _maxForwardSpeed = 10f;
		[Foldout("Speeds"), SerializeField]  private float _maxBackwardSpeed = 5f;

		[Foldout("Acceleration")][SerializeField] private float _acceleration = 1f;
		[Foldout("Acceleration")]
		[SerializeField, CurveRange(0f, 0f, 1f, 1f)]
		private AnimationCurve _accelerationCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
		[Foldout("Acceleration")][SerializeField, Min(0.01f)] private float _accelerationCurveDuration = 1f;
		[Foldout("Acceleration")][ShowNonSerializedField] private float _accelerationElapsed;
		[Foldout("Acceleration")][ShowNonSerializedField] private bool _wasAccelerating;

		[Foldout("Deceleration")][SerializeField] private float _deceleration = 1f;
		[Foldout("Deceleration")]
		[SerializeField, CurveRange(0f, 0f, 1f, 1f)]
		private AnimationCurve _DecelerationCurve;
		[Foldout("Deceleration")][SerializeField, Min(0.01f)] private float _DecelerationCurveDuration = 1f;
		[Foldout("Deceleration")][ShowNonSerializedField] private float _DecelerationElapsed;

		[Foldout("Braking"), CurveRange(0f, 0f, 1f, 1f), SerializeField] private AnimationCurve _brakingCurve;
		[Foldout("Braking"), SerializeField] private float _braking = 10f;
		[Foldout("Braking"), SerializeField] private float _brakingCurveDuration;
		[Foldout("Braking"), ShowNonSerializedField] private float _brakingElapsed;
		[Foldout("Braking"), ShowNonSerializedField] private bool _isBraking;

		[Foldout("Turning"), CurveRange(0f, 0f, 1f, 1f), SerializeField] private AnimationCurve _turningCurve;
		[Tooltip("The desired max turning speed")]
		[Foldout("Turning"), SerializeField] private float _turning;
		[Foldout("Turning"), Min(0.01f), SerializeField] private float _turningCurveDuration;
		[Foldout("Turning"), ShowNonSerializedField] private float _turningElapsed;
		[Foldout("Turning"), ShowNonSerializedField] private float _currentTurningSpeed;

		[Foldout("Items"), SerializeField, OnValueChanged(nameof(OnEquip)), AllowNesting] private LocomotionBaseItemSo currentBaseItem;
		private readonly List<ItemType> _validItemTypes = new List<ItemType>()
		{
			ItemType.Locomotion
		};
		public LocomotionBaseItemSo CurrentItem {get {return currentBaseItem;}}

        #endregion

		private void OnEnable()
		{
			if (_rb == null)
			{
				_rb = GetComponent<Rigidbody>();
			}

			if (currentBaseItem != null)
			{
				OnEquip();
			}
		}

		private void FixedUpdate()
		{
			#region Forward/Backward Movement
			// TODO: Rethink and rework brake system. See GameIdea.txt:Braking System Ideas
			_isBraking = Mathf.Abs(_moveDirection.magnitude) == 0f; // Auto brake if we are not giving any movement input
			
			// TODO: Add cruise control feature
			// Our target speed is always our top speed in the given direction
			float targetSpeed;
			if (_moveDirection.y > 0)
			{
				targetSpeed = _moveDirection.y * _maxForwardSpeed;
			}
			else if (_moveDirection.y < 0)
			{
				targetSpeed = _moveDirection.x * _maxBackwardSpeed;
			}
			else
			{
				targetSpeed = 0f;
			}

			float rate;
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
					Mathf.Approximately(_currentSpeed, 0f) // We are standing still
					|| Mathf.Sign(targetSpeed) == Mathf.Sign(_currentSpeed); // both + or -

				bool isAccelerating =
					Mathf.Abs(targetSpeed) > Mathf.Abs(_currentSpeed)
					&& sameDirection;

				if (isAccelerating != _wasAccelerating)
				{
					_accelerationElapsed = 0f;
					_DecelerationElapsed = 0f;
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
					_DecelerationElapsed += Time.deltaTime;

					float curveTime = Mathf.Clamp01(_DecelerationElapsed / _DecelerationCurveDuration);

					rate = _deceleration;
					curveMultiplier = 1f;

					if (_DecelerationCurve != null && _DecelerationCurve.length > 0)
					{
						curveMultiplier = _DecelerationCurve.Evaluate(curveTime);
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
			#endregion

			#region Turning
			float targetTurningSpeed = _moveDirection.x * _turning;
			if (!Mathf.Approximately(_moveDirection.x, 0f)) // We are turning
			{
				_turningElapsed += Time.fixedDeltaTime;
				float curveTime = Mathf.Clamp01(_turningElapsed / _turningCurveDuration);
				float turningCurveMultiplier = _turningCurve.Evaluate(curveTime);
				_currentTurningSpeed = Mathf.MoveTowards(
					_currentTurningSpeed, targetTurningSpeed, _turning * turningCurveMultiplier * Time.fixedDeltaTime);
			}
			else
			{
				if (!Mathf.Approximately(_currentTurningSpeed, 0f))
				{
					_currentTurningSpeed = Mathf.MoveTowards(_currentTurningSpeed, 0f, _turning * Time.fixedDeltaTime);
				}
				else
				{
					_turningElapsed = 0f;
					_currentTurningSpeed = 0f;
				}
			}
			#endregion

			_rb.angularVelocity = transform.up * _currentTurningSpeed;
			_rb.linearVelocity = velocity;
		}

		public void OnMove(InputAction.CallbackContext ctx)
		{
			_moveDirection = ctx.ReadValue<Vector2>();
		}

		[Button("Update Stat From Items")]
		private void OnEquip()
		{
			_maxForwardSpeed           = currentBaseItem.MaxForwardSpeed;
			_maxBackwardSpeed          = currentBaseItem.MaxBackwardSpeed;
			_turning                   = currentBaseItem.MaxTurnSpeed;
			
			_acceleration              = currentBaseItem.Acceleration;
			_accelerationCurve         = currentBaseItem.AccelerationCurve;
			_accelerationCurveDuration = currentBaseItem.AccelerationDuration;
			
			_deceleration              = currentBaseItem.Deceleration;
			_DecelerationCurveDuration = currentBaseItem.DecelerationDuration;
			_DecelerationCurve         = currentBaseItem.DecelerationCurve;
			
			_braking                   = currentBaseItem.Braking;
			_brakingCurveDuration      = currentBaseItem.BrakingDuration;
			_brakingCurve              = currentBaseItem.BrakingCurve;
		}
		public void OnEquip(BaseItem baseItem)
		{
			OnEquip();
		}
		public void OnUnequip(BaseItem baseItem)
		{
			
		}
		public void EquipItem(BaseItem baseItem)
		{
			if (ItemIsEquipable(baseItem))
			{
				currentBaseItem = (LocomotionBaseItemSo)baseItem;
				OnEquip();
			}
		}
		public bool UnequipItem(BaseItem baseItem)
		{
			if (ItemIsEquipable(baseItem))
			{
				EquipItem(baseItem);
				return true;
			}
			else
			{
				return false;
			}
		}
		public bool ItemIsEquipable(BaseItem baseItem)
		{
			return _validItemTypes.Contains(baseItem.Type);
		}
	}
}
