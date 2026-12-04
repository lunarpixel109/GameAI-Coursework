using System;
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
            if (a == null || !a.gameObject.activeInHierarchy) return 1; // Nulls are considered greater (i.e., they go to the end of the list)
            if (b == null || !b.gameObject.activeInHierarchy) return -1; // Nulls are considered greater (i.e., they go to the end of the list)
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


        if (Instance != null && Instance != this) {
            Destroy(this.gameObject);
        } else {
            Instance = this;
        }
    }

    private void Start() {
        allies = new List<AllyAgent>(FindObjectsByType<AllyAgent>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));

        for(int i = 0; i < allies.Count; i++) {
            AllyAgent ally = allies[i];
            if (ally.Role == Role.General) {
                _generals.Add(ally);
                _orders.Add(new Order { targetCell = null, type = OrderType.StopAttack });
            }
        }

        for (int i = 0; i < allies.Count; i++) {
            AllyAgent ally = allies[i];
            if (ally.Role == Role.Pawn) {
                AllyAgent closestGeneral = GetClosestGeneral(ally.transform.position);
                if (closestGeneral != null) {
                    int generalIndex = _generals.IndexOf(closestGeneral);
                    _pawns[ally] = generalIndex;
                    ally.UpdateGeneral(closestGeneral);
                }
            }
        }

        foreach (AllyAgent ally in allies) {
            ally.ToggleFSM(true);
        }

    }

    void Update() {

        for (int i = 0; i < _generals.Count; i++) {
            AllyAgent general = _generals[i];
            if (general == null || !general.gameObject.activeInHierarchy) {
                // General has been destroyed or removed, handle promotion logic
                PromotionLogic();
                break; // Exit the loop to avoid modifying the list while iterating
            }

        }

        for (int i = 0; i < _pawns.Count; i++) {
            AllyAgent pawn = new List<AllyAgent>(_pawns.Keys)[i];
            if (pawn == null || !pawn.gameObject.activeInHierarchy || _generals.Contains(pawn)) {
                // Pawn has been destroyed or removed, remove it from the dictionary
                _pawns.Remove(pawn);
                break; // Exit the loop to avoid modifying the dictionary while iterating
            }
        }

    }

    public List<AllyAgent> GetAlliesAssignedToGeneral(AllyAgent general, AllyAgent requestingAlly, bool includeSelf = false) {
        List<AllyAgent> assignedPawns = new List<AllyAgent>();
        if (!includeSelf && general == requestingAlly) {
            return assignedPawns; // Return empty list if the requesting ally is the general and includeSelf is false
        }

        if (!_generals.Contains(general)) {
            #if UNITY_EDITOR
            Debug.LogWarning($"General {general.name} is not registered in the GameManager.");
            #endif
            return assignedPawns;
        }

        if (!_pawns.ContainsValue(_generals.IndexOf(general))) {
            #if UNITY_EDITOR
            Debug.LogWarning($"No pawns are assigned to general {general.name}.");
            #endif
            return assignedPawns;
        }

        if (!_pawns[requestingAlly].Equals(_generals.IndexOf(general))) {
            #if UNITY_EDITOR
            Debug.LogWarning($"Requesting ally {requestingAlly.name} is not assigned to general {general.name}.");
            #endif
            return assignedPawns;
        }

        foreach (var kvp in _pawns) {
            if (kvp.Value == _generals.IndexOf(general)) {
                if (!includeSelf && kvp.Key == requestingAlly) {
                    continue; // Skip the requesting ally if includeSelf is false
                }
                assignedPawns.Add(kvp.Key);
            }
        }

        return assignedPawns;
    }


    public AllyAgent RequestGeneral(AllyAgent requestingAlly) {

        AllyAgent closestGeneral = GetClosestGeneral(requestingAlly.transform.position);
        if (closestGeneral == null) {
            #if UNITY_EDITOR
            Debug.LogWarning("No generals available to assign.");
            #endif
            if (_generals.Count < 1) {
                return null;
            } else {
                // Run promotion logic
                PromotionLogic();
                closestGeneral = GetClosestGeneral(requestingAlly.transform.position);
                if (closestGeneral == null) {
#if UNITY_EDITOR
                    Debug.LogWarning("No generals available even after promotion logic.");
#endif
                    return null;
                }
            }
        }
        if (!closestGeneral.gameObject.activeInHierarchy) {
            #if UNITY_EDITOR
            Debug.LogWarning("No generals available to assign.");
            #endif
            // Run promotion logic
            PromotionLogic();
            closestGeneral = GetClosestGeneral(requestingAlly.transform.position);
            if (closestGeneral == null || !closestGeneral.gameObject.activeInHierarchy) {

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
            if (general != null && general.gameObject.activeInHierarchy) {
                continue;
            }

            List<AllyAgent> assignedPawns = new List<AllyAgent>();
            foreach (var kvp in _pawns) {
                AllyAgent pawn = kvp.Key;
                if (kvp.Value == i && pawn != null && pawn.gameObject.activeInHierarchy && pawn.Role == Role.Pawn) {
                    assignedPawns.Add(pawn);
                }
            }

            if (assignedPawns.Count == 0) {
                _generals[i] = null;
                continue;
            }

            AllyAgent newGeneral = assignedPawns[0];
            _generals[i] = newGeneral;
            _pawns.Remove(newGeneral);
            newGeneral.UpdateGeneral(null);
            newGeneral.UpdateRole(Role.General);

            for (int j = 1; j < assignedPawns.Count; j++) {
                AllyAgent pawn = assignedPawns[j];
                pawn.UpdateGeneral(newGeneral);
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
            if (general == null || !general.gameObject.activeInHierarchy) {
                continue;
            }

            float distance = Vector3.Distance(position, general.transform.position);
            if (distance < closestDistance) {
                closestDistance = distance;
                closest = general;
            }
        }

        return closest;
    }



}
