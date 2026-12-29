using NaughtyAttributes;
using UnityEngine;

namespace Items
{
	public enum ItemType
	{
		Locomotion,
		Hull,
		TurretHousing,
		Gun,
		Ammo,
		Mod
	}
	
	/// <summary>
	/// The base class all future items will be inheriting from
	/// </summary>
	[CreateAssetMenu(fileName = "Item_", menuName = "Items/", order = 0)][System.Serializable]
	public class BaseItem : ScriptableObject
	{
		[AllowNesting] public string Name;
		[TextArea, AllowNesting] public string Description;
		[AllowNesting] public ItemType Type;
	}
}
