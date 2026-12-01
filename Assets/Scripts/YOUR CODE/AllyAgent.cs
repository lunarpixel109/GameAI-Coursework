using System.Collections.Generic;
using UnityEngine;

public class AllyAgent : SteeringAgent
{
	protected Attack.AttackType attackType = Attack.AttackType.AllyGun;
	private SteeringAgent nearestEnemy;

	public static SteeringAgent SharedEnemyTarget { get; private set; }
	public static float SharedTargetExpiryTime => sharedTargetExpiresAt;
	private static float sharedTargetExpiresAt;

	private const float SharedTargetDuration = 3.0f;

	private WeightedSteeringBehaviour[] WeightedSteeringBehaviours;


	protected override void InitialiseFromAwake() {

	}

	// Make sure we create the list of behaviours after Awake has been called on all components
	// as to not rely on remembering to call the base function in the correct place.
	protected override void InitialiseFromStart() {
		WeightedSteeringBehaviours = GetComponents<WeightedSteeringBehaviour>();


	}

	protected override void CooperativeArbitration(float deltaTime)
	{
		//base.CooperativeArbitration(deltaTime);

		SteeringVelocity = Vector3.zero;

		nearestEnemy = GetNearestAgent(transform.position, GameData.Instance.enemies);
		if (nearestEnemy != null)
		{
			float distanceToEnemy = (nearestEnemy.transform.position - transform.position).magnitude;
			if (distanceToEnemy <= Attack.AllyGunData.range)
			{
				SharedEnemyTarget = nearestEnemy;
				sharedTargetExpiresAt = Time.time + SharedTargetDuration;
				AttackWith(attackType);
			}
		}

		foreach (WeightedSteeringBehaviour behaviour in WeightedSteeringBehaviours) {
			if (behaviour.enabled) {
				SteeringVelocity += behaviour.UpdateBehaviour(this) * behaviour.weight;
				behaviour.DebugDraw(this); // Draw Debug lines
			}
		}

	}


	public float GetMaxAllowedSpeed() {
		return SteeringAgent.GetMaxSpeedAllowed(this);
	}

	protected override void UpdateDirection()
	{
		base.UpdateDirection();

		if (nearestEnemy == null)
		{
			return;
		}

		Vector3 difference = nearestEnemy.transform.position - transform.position;
		if (difference.sqrMagnitude <= Attack.AllyGunData.range * Attack.AllyGunData.range)
		{
			transform.up = Vector3.Normalize(new Vector3(difference.x, difference.y, 0.0f));
		}
	}
}
