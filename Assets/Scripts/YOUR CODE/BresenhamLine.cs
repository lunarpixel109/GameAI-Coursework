using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

    // AI Used to generate pseudocode for the Bresenham Line Algorithm and EstimateNormal. The code itself has been written by me.
static class Helpers {
    [CanBeNull]
    public static List<Vector2Int> GetLineOfSight(Vector2Int startCell, Vector2Int endCell) {

        int dx = Mathf.Abs(endCell.x - startCell.x);
        int dy = -Mathf.Abs(endCell.y - startCell.y);

        int stepX = (startCell.x < endCell.x) ? 1 : -1 ;
        int stepY = (startCell.y < endCell.y) ? 1 : -1 ;
        int error = dx + dy;

        int x = startCell.x;
        int y = startCell.y;

        int maxCells = Mathf.Max(dx, Mathf.Abs(dy)) + 1;

        List<Vector2Int> lineOfSight = new List<Vector2Int>();

        for (int i = 0; i < maxCells; i++) {

            lineOfSight.Add(new Vector2Int(x, y));

            if (x == endCell.x && y == endCell.y) {
                break;
            }

            if (!GameData.Instance.Map.IsNavigatable(x, y)) {
                break;
            }

            int doubleError = error * 2;

            if (doubleError >= dy) {

                error += dy;
                x += stepX;

            }

            if (doubleError <= dx) {
                error += dx;
                y += stepY;
            }

        }

        return lineOfSight;
    }

    public static Vector3 EstimateNormal(Vector2Int hitCell, Vector2Int previousCell) {
        Vector2Int step = previousCell - hitCell;

        if (step.x != 0 && step.y == 0) {
            return new Vector3(Mathf.Sign(step.x), 0, 0);
        }

        if (step.y != 0 && step.x != 0) {
            return new Vector3(0, Mathf.Sign(step.y), 0);
        }

        if (!GameData.Instance.Map.IsNavigatable(hitCell.x + step.x, hitCell.y)) {
            return new Vector3(Mathf.Sign(step.x), 0, 0);
        }

        if (!GameData.Instance.Map.IsNavigatable(hitCell.x, hitCell.y + step.y)) {
            return new Vector3(Mathf.Sign(step.x), 0, 0);
        }

        return new Vector3(step.x, step.y, 0).normalized;
    }
}
