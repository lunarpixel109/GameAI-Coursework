
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

// AI Pseudocode for the A* Pathfinding Algorithm. The code itself has been written, adapted and debugged by me.

public class Node {
    public int x;
    public int y;
    public float g; // cost from start
    public float h; // heuristic cost to goal
    public float f; // total cost

    public bool isWalkable => GameData.Instance.Map.IsNavigatable(x, y);

    public List<Node> connections;
    public List<float> costs;

    public Node parent;
}

public static class PathFinding {

    public static Node[] map;
    public static bool isMapInitialised = false;
    static ProfilerMarker _profilerMarker = new ProfilerMarker("PathFinding.FindPath");
    static ProfilerMarker _profilerMarkerInit = new ProfilerMarker("PathFinding.InitMap");
    public static void InitMap() {
        using (_profilerMarkerInit.Auto()) {
            if (isMapInitialised) {
                return;
            }

            map = new Node[Map.MapHeight * Map.MapWidth];


            for (int x = 0; x < Map.MapHeight; x++) {
                for (int y = 0; y < Map.MapWidth; y++) {
                    Node node = new Node();
                    node.x = x;
                    node.y = y;
                    node.connections = new List<Node>();
                    node.costs = new List<float>();
                    node.g = float.PositiveInfinity;
                    map[x * Map.MapWidth + y] = node;
                }
            }

            foreach (Node node in map) {
                if (!node.isWalkable) {
                    continue;
                }

                for (int dx = -1; dx <= 1; dx++) {
                    for (int dy = -1; dy <= 1; dy++) {
                        if (dx == 0 && dy == 0) {
                            continue;
                        }

                        int neighborX = node.x + dx;
                        int neighborY = node.y + dy;

                        if (neighborX < 0 || neighborX >= Map.MapHeight || neighborY < 0 || neighborY >= Map.MapWidth ||
                            !GameData.Instance.Map.IsNavigatable(neighborX, neighborY)) {
                            continue;
                        }

                        if (dx != 0 && dy != 0 &&
                            (!GameData.Instance.Map.IsNavigatable(node.x + dx, node.y) ||
                             !GameData.Instance.Map.IsNavigatable(node.x, node.y + dy))) {
                            continue;
                        }

                        Node neighborNode = map[neighborX * Map.MapWidth + neighborY];

                        if (neighborNode != null) {
                            node.connections.Add(neighborNode);
                            switch (GameData.Instance.Map.GetTerrainAt(neighborX, neighborY)) {
                                case Map.Terrain.Grass:
                                    node.costs.Add(1f);
                                    break;
                                case Map.Terrain.Mud:
                                    node.costs.Add(1.5f);
                                    break;
                                case Map.Terrain.Water:
                                    node.costs.Add(1.75f);
                                    break;
                            }
                        }
                    }
                }
            }

            isMapInitialised = true;
        }
    }

    public static float Heuristic(Node a, Node b) {
        float dx = Mathf.Abs(a.x - b.x);
        float dy = Mathf.Abs(a.y - b.y);
        return (dx + dy) + (1.4142f - 2f) * Mathf.Min(dx, dy);
    }

    public static List<Node> FindPath(Vector2Int start, Vector2Int goal) {

        using (_profilerMarker.Auto()) {
            InitMap();

            List<Node> openList = new List<Node>();
            HashSet<Node> closedList = new HashSet<Node>();

            Node startNode = map[start.x * Map.MapWidth + start.y];
            Node goalNode = map[goal.x * Map.MapWidth + goal.y];

            if (startNode == null || goalNode == null) {
                Debug.LogError("Start or goal node is null");
                return new List<Node>();
            }

            foreach (Node node in map) {
                node.g = float.PositiveInfinity;
                node.h = 0;
                node.f = float.PositiveInfinity;
                node.parent = null;
            }

            startNode.g = 0;
            startNode.h = Heuristic(startNode, goalNode);
            startNode.f = startNode.g + startNode.h;

            openList.Add(startNode);

            while (openList.Count > 0) {
                openList.Sort((x, y) => x.f.CompareTo(y.f));
                Node currentNode = openList[0];
                openList.RemoveAt(0);

                if (currentNode == goalNode) {
                    return ReconstructPath(currentNode);
                }

                closedList.Add(currentNode);

                for (int i = 0; i < currentNode.connections.Count; i++) {
                    Node neighbor = currentNode.connections[i];
                    if (closedList.Contains(neighbor)) {
                        continue;
                    }

                    float newG = currentNode.g + currentNode.costs[i];

                    if (newG < neighbor.g) {
                        neighbor.parent = currentNode;
                        neighbor.g = newG;
                        neighbor.h = Heuristic(neighbor, goalNode);
                        neighbor.f = neighbor.g + neighbor.h;

                        if (!openList.Contains(neighbor)) {
                            openList.Add(neighbor);
                        }
                    }
                }




            }


            return null;
        }

    }

    public static List<Node> ReconstructPath(Node currentNode) {
        List<Node> path = new List<Node>();
        while (currentNode != null) {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();
        return path;
    }

    public static List<Node> SimplifyPath(List<Node> path) {
        if (path.Count <= 2) {
            return path;
        }

        List<Node> simplePath = new List<Node>();
        simplePath.Add(path[0]);

        Vector2Int prevDirection = new Vector2Int(path[1].x - path[0].x, path[1].y - path[0].y);
        for (int i = 1; i < path.Count - 1; i++) {
            Vector2Int currentDirection = new Vector2Int(path[i + 1].x - path[i].x, path[i + 1].y - path[i].y);
            if (currentDirection != prevDirection) {
                simplePath.Add(path[i]);
            }
            prevDirection = currentDirection;
        }

        simplePath.Add(path[^1]);
        return simplePath;
    }


}
