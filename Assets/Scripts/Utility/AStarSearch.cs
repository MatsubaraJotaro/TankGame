using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class AStarSearch : MonoBehaviour {
    private class Node {
        public Vector2Int position;
        public float cost;
        public int predictCost; //予測コストはマンハッタン距離
        public Vector2Int rootPosition;
    }
    // startからgoalまでいけなければ(100, 100)を返す
    public static Vector2 GetNextDestination(Vector2Int start, Vector2Int goal, int[,] stageGrid) {
        if (start == goal) return start + 0.5f * Vector2.one;
        List<Node> openNodeList = new List<Node>();
        List<Vector2Int> closeNodePositionList = new List<Vector2Int>();
        Vector2Int stageSize = new Vector2Int(stageGrid.GetLength(0), stageGrid.GetLength(1));
        Vector2Int currentPosition = start;
        for (int x = -1; x < 2; x++) {
            for (int y = -1; y < 2; y++) {
                if (x == 0 && y == 0) continue;
                // if (x != 0 && y != 0) continue;
                Vector2Int openPosition = currentPosition + new Vector2Int(x, y);
                if (openPosition.x < 0 || stageSize.x <= openPosition.x || openPosition.y < 0 || stageSize.y <= openPosition.y) continue;
                if (stageGrid[openPosition.x, openPosition.y] == 1) continue;
                // 斜め移動は余裕を持って
                if (x < 0 && y < 0 && (stageGrid[currentPosition.x - 1, currentPosition.y] == 1 || stageGrid[currentPosition.x, currentPosition.y - 1] == 1)) continue;
                if (x > 0 && y < 0 && (stageGrid[currentPosition.x + 1, currentPosition.y] == 1 || stageGrid[currentPosition.x, currentPosition.y - 1] == 1)) continue;
                if (x < 0 && y > 0 && (stageGrid[currentPosition.x - 1, currentPosition.y] == 1 || stageGrid[currentPosition.x, currentPosition.y + 1] == 1)) continue;
                if (x > 0 && y > 0 && (stageGrid[currentPosition.x + 1, currentPosition.y] == 1 || stageGrid[currentPosition.x, currentPosition.y + 1] == 1)) continue;
                Node openNode = new Node();
                openNode.position = openPosition;
                openNode.cost = (x == 0 || y == 0) ? 1f : 1.4f;
                openNode.predictCost = Mathf.Abs(goal.x - openPosition.x) + Mathf.Abs(goal.y - openPosition.y);
                openNode.rootPosition = openPosition;
                openNodeList.Add(openNode);
            }
        }
        closeNodePositionList.Add(currentPosition);
        for (int i = 0; i < stageGrid.Length; i++) {
            if (openNodeList.Count == 0) break;
            openNodeList.Sort(delegate (Node node1, Node node2) {
                return (node1.cost + node1.predictCost).CompareTo(node2.cost + node2.predictCost);
            });
            Node currentNode = openNodeList[0];
            openNodeList.RemoveAt(0);
            currentPosition = currentNode.position;
            // DebugUtility.Log(currentPosition, currentNode.cost, currentNode.predictCost);
            if (currentPosition == goal) return currentNode.rootPosition + 0.5f * Vector2.one;
            for (int x = -1; x < 2; x++) {
                for (int y = -1; y < 2; y++) {
                    if (x == 0 && y == 0) continue;
                    // if (x != 0 && y != 0) continue;
                    Vector2Int openPosition = currentPosition + new Vector2Int(x, y);
                    if (closeNodePositionList.Contains(openPosition)) continue;
                    if (openPosition.x < 0 || stageSize.x <= openPosition.x || openPosition.y < 0 || stageSize.y <= openPosition.y) continue;
                    if (stageGrid[openPosition.x, openPosition.y] == 1) continue;
                    int bombCost = StageGrid.Instance.bombCheck[openPosition.x, openPosition.y] * 10; // 爆弾があったら進みたくない
                    float openCost = currentNode.cost + ((x == 0 || y == 0) ? 1f : 1.4f) + bombCost;
                    Node alreadyOpenedNode = openNodeList.Find(node => node.position == openPosition);
                    if (alreadyOpenedNode != null && alreadyOpenedNode.cost <= openCost) continue;
                    // 斜め移動は余裕を持って
                    if (x < 0 && y < 0 && (stageGrid[currentPosition.x - 1, currentPosition.y] == 1 || stageGrid[currentPosition.x, currentPosition.y - 1] == 1)) continue;
                    if (x > 0 && y < 0 && (stageGrid[currentPosition.x + 1, currentPosition.y] == 1 || stageGrid[currentPosition.x, currentPosition.y - 1] == 1)) continue;
                    if (x < 0 && y > 0 && (stageGrid[currentPosition.x - 1, currentPosition.y] == 1 || stageGrid[currentPosition.x, currentPosition.y + 1] == 1)) continue;
                    if (x > 0 && y > 0 && (stageGrid[currentPosition.x + 1, currentPosition.y] == 1 || stageGrid[currentPosition.x, currentPosition.y + 1] == 1)) continue;
                    Node openNode = new Node();
                    openNode.position = openPosition;
                    openNode.cost = openCost;
                    openNode.predictCost = Mathf.Abs(goal.x - openPosition.x) + Mathf.Abs(goal.y - openPosition.y); //予測コストはマンハッタン距離
                    openNode.rootPosition = currentNode.rootPosition;
                    openNodeList.Add(openNode);
                }
            }
            closeNodePositionList.Add(currentPosition);
        }
        DebugUtility.Log("can't find root", "start: " + start, "goal: " + goal);
        return 100 * Vector2Int.one;
    }

    // static void SortTest() {
    //     List<Node> nodes = new List<Node>();
    //     Node node1 = new Node();
    //     node1.cost = 1;
    //     node1.predictCost = 6;
    //     nodes.Add(node1);
    //     Node node2 = new Node();
    //     node1.cost = 1;
    //     nodes.Add(node2);
    //     node1.predictCost = 8;
    //     Node node3 = new Node();
    //     node1.cost = 1;
    //     node1.predictCost = 6;
    //     nodes.Add(node3);
    // }
}
