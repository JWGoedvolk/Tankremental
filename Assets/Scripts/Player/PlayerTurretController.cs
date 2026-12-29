using System.Collections.Generic;
using Items;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
	public class PlayerTurretController : MonoBehaviour, IItemEquipable
	{
		[Foldout("Pivots"), SerializeField] private Transform _turretRing;
		[Foldout("Pivots"), SerializeField] private Transform _turretBarrel;

		[Foldout("Constraints"), SerializeField] private float _gizmoRadius;
		[Foldout("Constraints"), MinMaxSlider(-180f, 180f), SerializeField] private Vector2 _elevationRange;
		[Foldout("Constraints"), MinMaxSlider(-180f, 180f), SerializeField] private Vector2 _traverseRange;

		[Foldout("Speeds"), ShowNonSerializedField] private Vector2 _lookInput;
		[InfoBox("Traverse is left/right turning, elevation is gun up/down turning")]
		[Foldout("Speeds"), SerializeField] private float _traverseSpeed; // TODO: Make turret traverse speed follow the same curve system as player movement
		[Foldout("Speeds"), SerializeField] private float _elevationSpeed; // TODO: Make gun elevation speed follow the same curve system as the player movement

		[Foldout("Items"), SerializeField] private TurretBaseItemSO _currentTurretItem;
		[Foldout("Items"), SerializeField] private GunBaseItemSO _currentGun;
		private TurretBaseItemSO _defaultTurretItem;
		private GunBaseItemSO _defaultGunItem;
		private readonly List<ItemType> _validItemTypes = new List<ItemType>()
		{
			ItemType.TurretHousing,
			ItemType.Gun
		};
		
		public BaseItem CurrentTurretItem
		{
			get
			{
				return _currentTurretItem;
			}
		}
		public BaseItem CurrentGun
		{
			get
			{
				return _currentGun;
			}
		}

		private void Awake()
		{
			_defaultTurretItem = _currentTurretItem;
			_defaultGunItem = _currentGun;
		}

		private void FixedUpdate()
		{
			_turretRing.Rotate(_turretRing.up, _traverseSpeed * _lookInput.x * Time.fixedDeltaTime);
			_turretBarrel.Rotate(_turretBarrel.right, _elevationSpeed * _lookInput.y * Time.fixedDeltaTime);
			
			// Constrain turret and barrel rotations
			if (_turretRing.rotation.y < _traverseRange.x)
			{
				_turretRing.rotation = new Quaternion(
					_turretRing.rotation.x,
					_traverseRange.x,
					_turretRing.rotation.z,
					_turretRing.rotation.w
					);
			}
			else if (_turretRing.rotation.y > _traverseRange.y)
			{
				_turretRing.rotation = new Quaternion(
					_turretRing.rotation.x,
					_traverseRange.y,
					_turretRing.rotation.z,
					_turretRing.rotation.w
					);
			}
			Vector3 barrelElevation = _turretBarrel.localEulerAngles;
			float pitch = Mathf.DeltaAngle(0f, barrelElevation.x);
			pitch = Mathf.Clamp(pitch, _elevationRange.x, _elevationRange.y);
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
				Vector3 maxLeft = center + Quaternion.AngleAxis(_traverseRange.x, axis) * _turretRing.forward * _gizmoRadius;
				Vector3 maxRight = center + Quaternion.AngleAxis(_traverseRange.y, axis) * _turretRing.forward * _gizmoRadius;
				Gizmos.DrawLine(center, maxLeft);
				Gizmos.DrawLine(center, maxRight);
			}
			if (_turretBarrel != null)
			{
				Gizmos.color = Color.red;
				Vector3 center = _turretBarrel.position;
				Vector3 axis = _turretRing.right;
				Vector3 minElevation = center + Quaternion.AngleAxis(_elevationRange.x, axis) * _turretRing.forward * _gizmoRadius;
				Vector3 maxElevation = center + Quaternion.AngleAxis(_elevationRange.y, axis) * _turretRing.forward * _gizmoRadius;
				Gizmos.DrawLine(center, minElevation);
				Gizmos.DrawLine(center, maxElevation);
			}
		}

		public void OnEquip(BaseItem baseItem)
		{
			switch (baseItem.Type)
			{
				case ItemType.TurretHousing:
					TurretBaseItemSO turretItem = (TurretBaseItemSO)baseItem;
					// turret traverse range
					_traverseRange = turretItem.TraverseRange;
					// turret turn speed
					_traverseSpeed = turretItem.TraverseSpeed;
					break;
				case ItemType.Gun:
					GunBaseItemSO gunItem = (GunBaseItemSO)baseItem;
					// gun elevation range
					_elevationRange = gunItem.ElevationRange;
					// gun elevation speed
					_elevationSpeed = gunItem.ElevationSpeed;
					break;
			}
		}
		
		public void OnUnequip(BaseItem baseItem)
		{
			throw new System.NotImplementedException();
		}
		public void EquipItem(BaseItem baseItem)
		{
			if (ItemIsEquipable(baseItem))
			{
				switch (baseItem.Type)
				{
					case ItemType.TurretHousing:
						_currentTurretItem = (TurretBaseItemSO)baseItem;
						break;
					case ItemType.Gun:
						_currentGun =  (GunBaseItemSO)baseItem;
						break;
					default:
						OnEquip(baseItem);
						break;
				}
			}
		}
		public void UnequipItem(BaseItem baseItem)
		{
			switch (baseItem.Type)
			{
				case ItemType.TurretHousing:
					_currentTurretItem = _defaultTurretItem;
					break;
				case ItemType.Gun:
					_currentGun = _defaultGunItem;
					break;
			}
		}
		public bool ItemIsEquipable(BaseItem baseItem)
		{
			return _validItemTypes.Contains(baseItem.Type);
		}
	}
}
