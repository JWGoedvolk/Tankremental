using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
	public class PlayerTurretController : MonoBehaviour
	{
		[Foldout("Pivots"), SerializeField] private Transform _turretRing;
		[Foldout("Pivots"), SerializeField] private Transform _turretBarrel;

		[Foldout("Constraints"), SerializeField] private float _gizmoRadius;
		[Foldout("Constraints"), MinMaxSlider(-180f, 180f), SerializeField] private Vector2 _barrelElevationRange;
		[Foldout("Constraints"), MinMaxSlider(-180f, 180f), SerializeField] private Vector2 _turretTraverseRange;

		[Foldout("Speeds"), ShowNonSerializedField] private Vector2 _lookInput;
		[InfoBox("Traverse is left/right turning, elevation is gun up/down turning")]
		[Foldout("Speeds"), SerializeField] private float _traverseSpeed;
		[Foldout("Speeds"), SerializeField] private float _elevationSpeed;

		private void FixedUpdate()
		{
			_turretRing.Rotate(_turretRing.up, _traverseSpeed * _lookInput.x * Time.fixedDeltaTime);
			_turretBarrel.Rotate(_turretBarrel.right, _elevationSpeed * _lookInput.y * Time.fixedDeltaTime);
			
			// Constrain turret and barrel rotations
			if (_turretRing.rotation.y < _turretTraverseRange.x)
			{
				_turretRing.rotation = new Quaternion(
					_turretRing.rotation.x,
					_turretTraverseRange.x,
					_turretRing.rotation.z,
					_turretRing.rotation.w
					);
			}
			else if (_turretRing.rotation.y > _turretTraverseRange.y)
			{
				_turretRing.rotation = new Quaternion(
					_turretRing.rotation.x,
					_turretTraverseRange.y,
					_turretRing.rotation.z,
					_turretRing.rotation.w
					);
			}
			Vector3 barrelElevation = _turretBarrel.localEulerAngles;
			float pitch = Mathf.DeltaAngle(0f, barrelElevation.x);
			pitch = Mathf.Clamp(pitch, _barrelElevationRange.x, _barrelElevationRange.y);
			barrelElevation.x = pitch;
			_turretBarrel.localEulerAngles = barrelElevation;
		}

		public void OnLook(InputAction.CallbackContext ctx)
		{
			_lookInput = ctx.ReadValue<Vector2>();
		}
		
		private void OnDrawGizmosSelected()
		{
			if (_turretRing != null)
			{
				Gizmos.color = Color.cyan;
				Vector3 center = _turretRing.position;
				Vector3 axis = _turretRing.up;
				Vector3 maxLeft = center + Quaternion.AngleAxis(_turretTraverseRange.x, axis) * _turretRing.forward * _gizmoRadius;
				Vector3 maxRight = center + Quaternion.AngleAxis(_turretTraverseRange.y, axis) * _turretRing.forward * _gizmoRadius;
				Gizmos.DrawLine(center, maxLeft);
				Gizmos.DrawLine(center, maxRight);
			}
			if (_turretBarrel != null)
			{
				Gizmos.color = Color.red;
				Vector3 center = _turretBarrel.position;
				Vector3 axis = _turretRing.right;
				Vector3 minElevation = center + Quaternion.AngleAxis(_barrelElevationRange.x, axis) * _turretRing.forward * _gizmoRadius;
				Vector3 maxElevation = center + Quaternion.AngleAxis(_barrelElevationRange.y, axis) * _turretRing.forward * _gizmoRadius;
				Gizmos.DrawLine(center, minElevation);
				Gizmos.DrawLine(center, maxElevation);
			}
		}
	}
}
