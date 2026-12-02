using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public enum OrderType {
    StopAttack,
    Attack
}

public struct Order {
    public Vector2Int? targetCell;
    public OrderType type;
}

public class GameManager : MonoBehaviour {

    public static GameManager Instance { get; private set; }


    [SerializeField] private List<AllyAgent> allies = new List<AllyAgent>();


    private List<AllyAgent> _generals = new List<AllyAgent>();
    private Dictionary<AllyAgent, int> _pawns = new Dictionary<AllyAgent, int>(); // Dictionary to keep track of which general each pawn is assigned to (key: pawn, value: index of general in _generals list)


    [CanBeNull]
    public AllyAgent AreAnyInCombat(AllyAgent other) {

        List<AllyAgent> generalsSortedByDistance = new List<AllyAgent>(_generals);
        generalsSortedByDistance.Sort((a, b) => {
            float distanceA = (a.transform.position - other.transform.position).sqrMagnitude;
            float distanceB = (b.transform.position - other.transform.position).sqrMagnitude;
            return distanceA.CompareTo(distanceB);
        });

        foreach (AllyAgent general in generalsSortedByDistance) {
            if (general == null || general == other) {
                continue; // Skip null generals and the requesting ally itself
            }

            if (general.StateMachineRunner.StateMachine.currentState == "Engage") {
                return general;
            }
        }

        return null;

    }


    private List<Order> _orders = new List<Order>(); // List of orders that generals have issued (parralel list to _generals)


    void Awake() {
        allies = new List<AllyAgent>(FindObjectsByType<AllyAgent>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));


    }

    void Update() {

        for (int i = 0; i < _generals.Count; i++) {
            AllyAgent general = _generals[i];
            if (general == null) {
                // General has been destroyed or removed, handle promotion logic
                PromotionLogic();
                break; // Exit the loop to avoid modifying the list while iterating
            }

        }

    }


    public AllyAgent RequestGeneral(AllyAgent requestingAlly) {

        AllyAgent closestGeneral = GetClosestGeneral(requestingAlly.transform.position);
        if (closestGeneral == null) {
            #if UNITY_EDITOR
            Debug.LogWarning("No generals available to assign.");
            #endif
            // Run promotion logic
            PromotionLogic();
            closestGeneral = GetClosestGeneral(requestingAlly.transform.position);
            if (closestGeneral == null) {
#if UNITY_EDITOR
                Debug.LogWarning("No generals available even after promotion logic.");
#endif
                return null;
            }

            return closestGeneral;

        }

        int generalIndex = _generals.IndexOf(closestGeneral);
        if (generalIndex == -1) {
            _generals.Add(closestGeneral);
            generalIndex = _generals.Count - 1;
        }

        _pawns[requestingAlly] = generalIndex; // Assign the requesting ally to the closest general

        return closestGeneral;

    }

    public Order? RequestOrder(AllyAgent requestingAlly) {
        if (!_pawns.ContainsKey(requestingAlly)) {
            #if UNITY_EDITOR
            Debug.Log($"Pawn {requestingAlly.name} is not assigned to any general.");
            #endif
            return null;
        }

        int generalIndex = _pawns[requestingAlly];
        if (generalIndex < 0 || generalIndex >= _orders.Count) {
            #if UNITY_EDITOR
            Debug.LogWarning("General index out of bounds for pawn's assigned general.");
            #endif
            return null;
        }

        return _orders[generalIndex];

    }

    public void IssueOrder(AllyAgent general, Order order) {
        int generalIndex = _generals.IndexOf(general);
        if (generalIndex == -1) {
            #if UNITY_EDITOR
            Debug.LogWarning($"General {general.name} is not registered in the GameManager.");
            #endif
            return;
        }

        if (generalIndex < _orders.Count) {
            _orders[generalIndex] = order; // Update existing order
        } else {
            _orders.Add(order); // Add new order
        }
    }

    // This method is intended to be called when a general is defeated or removed from the game
    public void PromotionLogic() {

        for (int i = 0; i < _generals.Count; i++) {
            AllyAgent general = _generals[i];
            if (general != null) {
                // Get all pawns assigned to destroyed general
                List<AllyAgent> assignedPawns = new List<AllyAgent>();
                foreach (var kvp in _pawns) {
                    if (kvp.Value == i) {
                        assignedPawns.Add(kvp.Key);
                    }
                }

                // Promote the first pawn to general and reassign the rest
                if (assignedPawns.Count > 0) {
                    AllyAgent newGeneral = assignedPawns[0];
                    _generals[i] = newGeneral;
                }
            }
        }

    }

    AllyAgent GetClosestGeneral(Vector3 position) {
        if (_generals.Count == 0) {
            return null;
        }
        AllyAgent closest = null;
        float closestDistance = float.MaxValue;

        foreach (AllyAgent general in _generals) {
            float distance = Vector3.Distance(position, general.transform.position);
            if (distance < closestDistance) {
                closestDistance = distance;
                closest = general;
            }
        }

        return closest;
    }



}

