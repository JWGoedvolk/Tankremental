using UnityEngine;

namespace Items
{
	public class TurretBaseItemSO : BaseItem
	{
		[SerializeField] private Vector2 _traverseRange;
		[SerializeField] private float _traverseSpeed;

		public Vector2 TraverseRange
		{
			get
			{
				return _traverseRange;
			}
		}
		public float TraverseSpeed
		{
			get
			{
				return _traverseSpeed;
			}
		}
	}
}
