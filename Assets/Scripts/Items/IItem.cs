namespace Items
{
	public enum ItemType
	{
		Locomotion,
		Hull,
		TurretHousing,
		Gun,
		Ammo
	}
	public interface IItem
	{
		public string Name { get; }
		public string Description { get; }
		public ItemType Type { get; }
	}
}
