
    using UnityEngine;

    public class HoldDistanceBehaviour: WeightedSteeringBehaviour {

        public float safeDistance = 18f;
        public float buffer = 2f;

        public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent) {
            desiredVelocity = Vector3.zero;

            var self = (AllyAgent)steeringAgent;
            if (self && self.CurrentlyEngaged != null) {
                Vector3 awayFrom = steeringAgent.transform.position - self.CurrentlyEngaged.transform.position;
                awayFrom.z = 0;
                float distance = awayFrom.magnitude;
                if (distance < 0.0001f) {
                    Vector3 directionAway = awayFrom / distance;
                    if (distance < safeDistance - buffer) {
                        desiredVelocity = directionAway * self.GetMaxAllowedSpeed();
                    } else if (distance > safeDistance + buffer) {
                        desiredVelocity = -directionAway * self.GetMaxAllowedSpeed();
                    } else {
                        desiredVelocity = Vector3.zero;
                    }
                }



            }

            steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
            return steeringVelocity;


        }

    }
