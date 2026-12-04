using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

public class AllyAgent : SteeringAgent
{
	protected Attack.AttackType attackType = Attack.AttackType.AllyGun;
	private SteeringAgent nearestEnemy;

	public static SteeringAgent SharedEnemyTarget { get; private set; }
	public static float SharedTargetExpiryTime => sharedTargetExpiresAt;
	private static float sharedTargetExpiresAt;

	public SteeringAgent CurrentlyEngaged {
		get {
			if (SharedEnemyTarget != null && Time.time <= sharedTargetExpiresAt) {
				return SharedEnemyTarget;
			} else {
				return null;
			}
		}
	}

	private const float SharedTargetDuration = 3.0f;

	private float _fsmUpdateTimer = 0.0f;
	private float _fsmUpdateFreqency = 5f; // Update the FSM at 5Hz

	private WeightedSteeringBehaviour[] WeightedSteeringBehaviours;

	protected Role _role;

	public StateMachineRunner StateMachineRunner { get; private set; }

	public Attack.AttackType AttackType {
		get => attackType;
	}

	private AllyAgent _general = null;

	public AllyAgent General {
		get => _general;
	}

	public Role Role {
		get => _role;
	}

	static ProfilerMarker _cooperativeArbitrationMarker = new ProfilerMarker("Agent.CooperativeArbitration");


	protected override void InitialiseFromAwake() {
		StateMachineRunner = gameObject.AddComponent<StateMachineRunner>();
		StateMachineRunner.StateMachine = _role == Role.General ? StateMachineFactory.CreateStateMachine(this, Role.General) : StateMachineFactory.CreateStateMachine(this, Role.Pawn);
		StateMachineRunner.enabled = false;

		gameObject.AddComponent<WanderBehaviour>().weight = 1f;
		gameObject.GetComponent<WanderBehaviour>().enabled = false;

		gameObject.AddComponent<PathfindBehaviour>().weight = 1f;
		gameObject.GetComponent<PathfindBehaviour>().enabled = false;

		gameObject.AddComponent<ArriveBehaviour>().weight = 1f;
		gameObject.GetComponent<ArriveBehaviour>().enabled = false;


		gameObject.AddComponent<AvoidBehaviour>().weight = 1.6f;
		gameObject.GetComponent<AvoidBehaviour>().enabled = false;

		gameObject.AddComponent<HoldDistanceBehaviour>().weight = 1f;
		gameObject.GetComponent<HoldDistanceBehaviour>().enabled = false;

		gameObject.AddComponent<FlockingBehaviour>().weight = 0.2f;
		gameObject.GetComponent<FlockingBehaviour>().enabled = false;

	}

	public void ToggleFSM(bool enable) {
		StateMachineRunner.enabled = enable;
	}

	// Make sure we create the list of behaviours after Awake has been called on all components
	// as to not rely on remembering to call the base function in the correct place.
	protected override void InitialiseFromStart() {
		WeightedSteeringBehaviours = GetComponents<WeightedSteeringBehaviour>();

		AllyAgent requestedGeneral = GameManager.Instance.RequestGeneral(this);

		if (requestedGeneral == this) {
			UpdateRole(Role.General);
		}



		base.InitialiseFromStart();

	}

	protected override void CooperativeArbitration(float deltaTime)
	{
		//base.CooperativeArbitration(deltaTime);

		_cooperativeArbitrationMarker.Begin();

		SteeringVelocity = Vector3.zero;

		AvoidBehaviour obstacleAvoidance = null;
		Vector3 obstacleAvoidanceSteering = Vector3.zero;

		bool isAvoidingObstacle = false;

		foreach (WeightedSteeringBehaviour behaviour in WeightedSteeringBehaviours) {
			if (behaviour.enabled) {
				if (behaviour is AvoidBehaviour) {
					obstacleAvoidance = behaviour as AvoidBehaviour;
					isAvoidingObstacle = obstacleAvoidance.IsAvoidingObstacle;
				}
				float weight = behaviour.weight;
				if (isAvoidingObstacle && behaviour is AvoidBehaviour) {
					weight *= 1.2f; // Increase the weight of obstacle avoidance when avoiding an obstacle
				}
				//obstacleAvoidanceSteering = obstacleAvoidance.UpdateBehaviour(this) * behaviour.weight;
				SteeringVelocity += behaviour.UpdateBehaviour(this) * weight;
				//behaviour.DebugDraw(this);
			}
		}
		SteeringVelocity = new Vector3(SteeringVelocity.x, SteeringVelocity.y, 0.0f);

		nearestEnemy = SteeringAgent.GetNearestAgent(transform.position, GameData.Instance.enemies);
		float range = Attack.AllyGunData.range;
		bool hasLineOfSight = nearestEnemy != null && Helpers.HasLineOfSight(transform.position, nearestEnemy.transform.position);
		if (nearestEnemy != null && (nearestEnemy.transform.position - transform.position).magnitude <= range && hasLineOfSight) {

			SharedEnemyTarget = nearestEnemy;
			sharedTargetExpiresAt = Time.time + SharedTargetDuration;
			AttackWith(Attack.AttackType.AllyGun);
		}


		if (_role == Role.Pawn) {
			gameObject.GetComponent<SpriteRenderer>().color = Color.darkRed;
		} else if (_role == Role.General) {
			gameObject.GetComponent<SpriteRenderer>().color = Color.darkKhaki;
		} else {
			gameObject.GetComponent<SpriteRenderer>().color = Color.red;
		}

		_cooperativeArbitrationMarker.End();

	}

	public void UpdateGeneral(AllyAgent general) {
		_general = general;
	}

	public void UpdateRole(Role newRole) {
		if (_role == newRole) {
			return;
		}

		StateMachineRunner.StateMachine.Exit();
		_role = newRole;
		StateMachineRunner.enabled = false;
		StateMachineRunner.StateMachine = StateMachineFactory.CreateStateMachine(this, _role);
		StateMachineRunner.enabled = true;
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
