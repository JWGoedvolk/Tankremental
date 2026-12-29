using System.Collections.Generic;
using UnityEngine;

namespace Items
{
	/// <summary>
	/// Marks that an item can be equipped in a system. Call OnEquip
	/// </summary>
	public interface IItemEquipable
	{
		/// <summary>
		/// Call when the item gets equipped
		/// </summary>
		/// <param name="baseItem">The item to be equipped</param>
		public void OnEquip(BaseItem baseItem)
		{
			Debug.Log("OnEquip");
		}
		
		/// <summary>
		/// Sets the item to its default starting item
		/// </summary>
		/// <param name="baseItem">The item to be unequipped</param>
		public void OnUnequip(BaseItem baseItem);

		/// <summary>
		/// Equips the given item and call OnEquip with that item
		/// </summary>
		/// <param name="baseItem"></param>
		public void EquipItem(BaseItem baseItem);

		/// <summary>
		/// Unequips the current item matching the passed in item
		/// </summary>
		/// <param name="baseItem">The item to be unequipped</param>
		/// <returns>Returns true if the given item was unequipped</returns>
		public void UnequipItem(BaseItem baseItem);

		/// <summary>
		/// Checks whether the item can be equipped by the current script
		/// </summary>
		/// <param name="baseItem">The item to be equipped</param>
		/// <returns>True if valid</returns>
		public bool ItemIsEquipable(BaseItem baseItem);
	}
}
