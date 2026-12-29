using System;
using Player;
using UnityEngine;

namespace Items
{
	public class ItemManager : MonoBehaviour
	{
		[SerializeField] private PlayerMovement _playerMovement;
		[SerializeField] private PlayerTurretController _playerTurretController;

		void Awake()
		{
			if (_playerMovement == null)
			{
				Debug.LogWarning("No player movement assigned to item manager");
			}
			if (_playerTurretController == null)
			{
				Debug.LogWarning("No player turrets assigned to item manager");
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
							_playerTurretController.EquipItem(baseItem);
							break;
						case ItemType.Gun:
							if (_playerTurretController == null)
							{
								throw new NullReferenceException($"No player turrets assigned to item manager: {gameObject.name}");
							}
							_playerTurretController.EquipItem(baseItem);
							break;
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
	}
}
