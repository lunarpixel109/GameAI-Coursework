using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public static class StateMachineFactory {

    [CanBeNull]
    public static StateMachine CreateStateMachine(AllyAgent agent, Role role) {

        switch (role) {
            case Role.General:
                return new StateMachine(agent, new Dictionary<string, StateBase>() {
                    { "Patrol", new PatrolState() },
                    { "Engage", new EngageState() },
                    { "Support", new SupportState() }
                }, new List<Transition>() {
                    new () { TransitionName = "EngagingEnemy", FromState = "Patrol", ToState = "Engage" },
                    new () { TransitionName = "EnemyDefeated", FromState = "Engage", ToState = "Patrol" },
                    new () { TransitionName = "SupportNeeded", FromState = "Patrol", ToState = "Support" },
                    new () { TransitionName = "ArrivedAtSupport", FromState = "Support", ToState = "Engage" },
                    new () { TransitionName = "SupportCancelled", FromState = "Support", ToState = "Patrol" }
                });
            case Role.Pawn:
                return new StateMachine(agent, new Dictionary<string, StateBase>() {
                    { "Rank", new RankState() },
                    { "Attack", new PawnAttackState() }
                }, new List<Transition>() {
                    new() { TransitionName = "Attack", FromState = "Rank", ToState = "Attack" },
                    new() { TransitionName = "Rank", FromState = "Attack", ToState = "Rank" }
                });

            default:
                return null;

        }

    }

}
