using System;
using NaughtyAttributes;
using Player;
using UnityEngine;

namespace Items
{
	public class ItemManager : MonoBehaviour
	{
		[SerializeField] private PlayerMovement _playerMovement;
		[SerializeField] private PlayerTurretController _playerTurretController;
		
		[SerializeField] private LocomotionBaseItemSo _defaultLocomotionItem;

		void OnEnable()
		{
			if (_playerMovement == null)
			{
				Debug.LogWarning("No player movement assigned to item manager");
			}
			else
			{
				_defaultLocomotionItem = _playerMovement.CurrentItem;
			}
		}

		private void OnTriggerEnter(Collider other)
		{
			if (other.CompareTag("Item"))
			{
				ItemPickUp item = other.GetComponent<ItemPickUp>();
				BaseItem baseItem = item.baseItem;
				if (baseItem == null)
				{
					throw new ArgumentNullException($"Item {other.name} was picked up but no item is assigned to it");
				}
				
				Debug.Log($"{gameObject.name} picked up {other.name}");

				if (item.IsAutoEquipped)
				{
					switch (baseItem.Type)
					{
						case ItemType.Locomotion:
							if (_playerMovement == null)
							{
								throw new NullReferenceException($"No player movement assigned to item manager: {gameObject.name}");
							}
							_playerMovement.EquipItem(baseItem);
							break;
						case ItemType.Hull:
							throw new NotImplementedException("Hull system not implemented yet");

						case ItemType.TurretHousing:
							if (_playerTurretController == null)
							{
								throw new NullReferenceException($"No player turrets assigned to item manager: {gameObject.name}");
							}
							throw new NotImplementedException("Turret item system not implemented yet");
						case ItemType.Gun:
							throw new NotImplementedException("Player weapons system not implemented yet");
						case ItemType.Ammo:
							throw new NotImplementedException("Player weapons system not implemented yet");
					}

					item.OnPickup();
				}
				else
				{
					item.OnPickup();
				}
			}
		}

		[Button]
		public void OnDropLocomotion()
		{
			if (_playerMovement == null)
			{
				throw new NullReferenceException("No player movement assigned to item manager");
			}
			
			// TODO: Think about spawning the dropped item as a new pick up item game object
			_playerMovement.UnequipItem(_playerMovement.CurrentItem);
			_playerMovement.EquipItem(_defaultLocomotionItem);
		}
	}
}
