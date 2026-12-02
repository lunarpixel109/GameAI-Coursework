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

	private float _fsmUpdateTimer = 0.0f;
	private float _fsmUpdateFreqency = 5f; // Update the FSM at 5Hz

	private WeightedSteeringBehaviour[] WeightedSteeringBehaviours;

	private Role _role;

	public StateMachineRunner StateMachineRunner { get; private set; }

	public Attack.AttackType AttackType {
		get => attackType;
	}

	private AllyAgent _general = null;

	public AllyAgent General {
		get => _general;
	}

	protected override void InitialiseFromAwake() {
		StateMachineRunner = GetComponent<StateMachineRunner>();
		if (StateMachineRunner == null) {
			StateMachineRunner = gameObject.AddComponent<StateMachineRunner>();
		}

		gameObject.AddComponent<WanderBehaviour>().weight = 0.7f;
		gameObject.AddComponent<WanderBehaviour>().enabled = false;

		gameObject.AddComponent<PathfindBehaviour>().weight = 0.7f;
		gameObject.GetComponent<PathfindBehaviour>().enabled = false;

		gameObject.AddComponent<ArriveBehaviour>().weight = 0.7f;
		gameObject.GetComponent<ArriveBehaviour>().enabled = false;


		gameObject.AddComponent<AvoidBehaviour>().weight = 1f;
		gameObject.AddComponent<AvoidBehaviour>().enabled = false;

	}

	// Make sure we create the list of behaviours after Awake has been called on all components
	// as to not rely on remembering to call the base function in the correct place.
	protected override void InitialiseFromStart() {
		WeightedSteeringBehaviours = GetComponents<WeightedSteeringBehaviour>();

		_role = Role.Pawn;

		AllyAgent requestedGeneral = GameManager.Instance.RequestGeneral(this);

		if (requestedGeneral == this) {
			UpdateRole(Role.General);
		}



		base.InitialiseFromStart();

	}

	protected override void CooperativeArbitration(float deltaTime)
	{
		//base.CooperativeArbitration(deltaTime);

		SteeringVelocity = Vector3.zero;



		foreach (WeightedSteeringBehaviour behaviour in WeightedSteeringBehaviours) {
			if (behaviour.enabled) {
				SteeringVelocity += behaviour.UpdateBehaviour(this) * behaviour.weight;
				behaviour.DebugDraw(this); // Draw Debug lines
			}
		}

	}

	public void UpdateGeneral(AllyAgent general) {
		_general = general;
	}

	public void UpdateRole(Role newRole) {
		_role = newRole;
		StateMachineRunner.StateMachine = StateMachineFactory.CreateStateMachine(this, _role);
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
