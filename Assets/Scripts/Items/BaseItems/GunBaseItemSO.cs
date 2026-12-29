using UnityEngine;

namespace Items
{
	public class GunBaseItemSO : BaseItem
	{
		[SerializeField] private Vector2 _elevationRange;
		[SerializeField] private float _elevationSpeed;
		
		public Vector2 ElevationRange
		{
			get
			{
				return _elevationRange;
			}
		}
		public float ElevationSpeed
		{
			get
			{
				return _elevationSpeed;
			}
		}
	}
}
