using System.Collections.Generic;

namespace Items
{
	public interface IItemEquipable
	{
		/// <summary>
		/// Call when the item gets equipped
		/// </summary>
		/// <param name="baseItem">The item to be equipped</param>
		public void OnEquip(BaseItem baseItem);
		
		/// <summary>
		/// Call when the item gets unequipped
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
		public bool UnequipItem(BaseItem baseItem);

		/// <summary>
		/// Checks whether the item can be equipped by the current script
		/// </summary>
		/// <param name="baseItem">The item to be equipped</param>
		/// <returns>True if valid</returns>
		public bool ItemIsEquipable(BaseItem baseItem);
	}
}
