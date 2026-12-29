using NaughtyAttributes;
using UnityEngine;

namespace Items
{
	/// <summary>
	/// This is the base of Locomotion Items. Locomotion items will determine how the player moves around by changing (for now) acceleration and deceleration curves and values and changing top speeds
	/// All the values for the items will be managed by their respective system scripts
	/// TODO: reword this for clarity
	/// </summary>
	
	[CreateAssetMenu(fileName = "Item_Locomotion_", menuName = "Items/Locomotion", order = 0)]
	public class LocomotionBaseItemSo : BaseItem
	{
		[AllowNesting][Foldout("Speed")][SerializeField] private float _maxForwardSpeed;
		[AllowNesting][Foldout("Speed")][SerializeField] private float _maxBackwardSpeed;
		[AllowNesting][Foldout("Speed")][SerializeField] private float _maxTurnSpeed;
		
		[AllowNesting][Foldout("Acceleration")][SerializeField] private float _acceleration;
		[AllowNesting][Foldout("Acceleration")][SerializeField] private float _accelerationDuration;
		[AllowNesting][Foldout("Acceleration")][CurveRange(0f, 0f, 1f, 1f)][SerializeField] private AnimationCurve _accelerationCurve;
		
		[AllowNesting][Foldout("Deceleration")][SerializeField] private float _deceleration;
		[AllowNesting][Foldout("Deceleration")][SerializeField] private float _decelerationDuration;
		[AllowNesting][Foldout("Deceleration")][CurveRange(0f, 0f, 1f, 1f)][SerializeField] private AnimationCurve _decelerationCurve;
		
		[AllowNesting][Foldout("Braking"), SerializeField] private float _braking;
		[AllowNesting][Foldout("Braking")][SerializeField] private float _brakingDuration;
		[AllowNesting][Foldout("Braking"), CurveRange(0f, 0f, 1f, 1f), SerializeField] private AnimationCurve _brakingCurve;

		public float MaxForwardSpeed { get { return _maxForwardSpeed; } }
		public float MaxBackwardSpeed { get { return _maxBackwardSpeed; } }
		public float MaxTurnSpeed { get { return _maxTurnSpeed; } }
		
		public float Acceleration { get { return _acceleration; } }
		public float AccelerationDuration { get { return _accelerationDuration; } }
		public AnimationCurve AccelerationCurve { get { return _accelerationCurve; } }
		
		public float Deceleration { get { return _deceleration; } }
		public float DecelerationDuration { get { return _decelerationDuration; } }
		public AnimationCurve DecelerationCurve { get { return _decelerationCurve; } }
		
		public float Braking { get { return _braking; } }
		public float BrakingDuration { get { return _brakingDuration; } }
		public AnimationCurve BrakingCurve { get { return _brakingCurve; } }
	}
}
