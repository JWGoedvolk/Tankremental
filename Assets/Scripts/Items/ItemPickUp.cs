using System;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace Items
{
	public class ItemPickUp : MonoBehaviour, IPickupable
	{
		[SerializeField] public BaseItem baseItem;
		[ShowNonSerializedField] private bool _isPickedUp = false;
		[SerializeField] private bool _isDestroyedOnPickup = false;
		[SerializeField] private bool _isAutoEquipped = false;
		[SerializeField] private UnityEvent _onPickup;
		[SerializeField] private UnityEvent _onDrop;
		
		public bool IsAutoEquipped
		{
			get
			{
				return _isAutoEquipped;
			}
		}

		/// <summary>
		/// What should happen when this gets picked up
		/// </summary>
		/// <returns>The item that was picked up</returns>
		public void OnPickup()
		{
			_isPickedUp = true;
			_onPickup?.Invoke();

			if (_isDestroyedOnPickup)
			{
				Destroy(gameObject);
			}
		}
		
		/// <summary>
		/// What happens when this item gets dropped
		/// </summary>
		/// <exception cref="NotImplementedException"></exception>
		public void OnDrop()
		{
			throw new System.NotImplementedException("Item dropping has not been implemented yet");
		}
	}
}
