using NaughtyAttributes;
using UnityEngine;

namespace Items
{
	/// <summary>
	/// This is the base of Locomotion Items. Locomotion items will determine how the player moves around by changing (for now) acceleration and deceleration curves and values and changing top speeds
	/// All the values for the items will be managed by their respective system scripts
	/// TODO: reword this for clarity
	/// </summary>
	[CreateAssetMenu(fileName = "ItemLocomotion_", menuName = "Items/Locomotion", order = 0)]
	public class LocomotionItemSO : ScriptableObject, IItem
	{
		public string Name { get; private set; }
		[TextArea]
		public string Description { get; private set; }
		public ItemType Type
		{
			get
			{
				return ItemType.Locomotion;
			}
		}
		[Foldout("Speed")][SerializeField]
		private float _maxForwardSpeed;
		[Foldout("Speed")][SerializeField]
		private float _maxBackwardSpeed;
		[Foldout("Speed")][SerializeField]
		private float _maxTurnSpeed;
		[Foldout("Acceleration")][SerializeField]
		private float _acceleration;
		[Foldout("Acceleration")][CurveRange(0f, 0f, 1f, 1f)][SerializeField]
		private AnimationCurve _accelerationCurve;
		[Foldout("Acceleration")][SerializeField]
		private float _accelerationDuration;
		[Foldout("Deceleration")][SerializeField]
		private float _deceleration;
		[Foldout("Deceleration")][SerializeField]
		private float _decelerationDuration;
		[Foldout("Deceleration")][CurveRange(0f, 0f, 1f, 1f)][SerializeField]
		private AnimationCurve _decelerationCurve;

		public float MaxForwardSpeed { get { return _maxForwardSpeed; } }
		public float MaxBackwardSpeed { get { return _maxBackwardSpeed; } }
		public float MaxTurnSpeed { get { return _maxTurnSpeed; } }
		public float Acceleration { get { return _acceleration; } }
		public float AccelerationDuration { get { return _accelerationDuration; } }
		public float Deceleration { get { return _deceleration; } }
		public float DecelerationDuration { get { return _decelerationDuration; } }
		public AnimationCurve AccelerationCurve { get { return _accelerationCurve; } }
		public AnimationCurve DecelerationCurve { get { return _decelerationCurve; } }
	}
}
