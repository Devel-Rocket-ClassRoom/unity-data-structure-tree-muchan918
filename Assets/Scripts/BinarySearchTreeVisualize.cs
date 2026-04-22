using System;
using System.Collections.Generic;
using UnityEngine;

public class BinarySearchTreeVisualize<TKey, TValue> : MonoBehaviour
    where TKey : IComparable<TKey>
{
    public GameObject Node;
    public GameObject Edge;

    public void PlaceNodePow(TreeNode<TKey, TValue> node, float x, float y, float xOffset, Vector3? parentPos = null)
    {
        if (node == null) return;

        Vector3 pos = new Vector3(x, y, 0);
        GameObject obj = Instantiate(Node, pos, Quaternion.identity);
        obj.GetComponent<NodeVisualize>().SetText(node);

        if (parentPos.HasValue)
            DrawEdge(parentPos.Value, pos);

        PlaceNodePow(node.Left, x - xOffset, y - 100f, xOffset / 2, pos);
        PlaceNodePow(node.Right, x + xOffset, y - 100f, xOffset / 2, pos);
    }

    public void PlaceNodeLevelOrder(TreeNode<TKey, TValue> root)
    {
        if (root == null) return;

        var levels = new List<List<TreeNode<TKey, TValue>>>();
        var queue = new Queue<(TreeNode<TKey, TValue> node, int depth)>();
        var positions = new Dictionary<TreeNode<TKey, TValue>, Vector3>(); // 위치 저장
        var parents = new Dictionary<TreeNode<TKey, TValue>, TreeNode<TKey, TValue>>(); // 부모 저장

        queue.Enqueue((root, 0));

        while (queue.Count > 0)
        {
            var (node, depth) = queue.Dequeue();

            while (levels.Count <= depth)
                levels.Add(new List<TreeNode<TKey, TValue>>());

            levels[depth].Add(node);

            if (node.Left != null)
            {
                queue.Enqueue((node.Left, depth + 1));
                parents[node.Left] = node;
            }
            if (node.Right != null)
            {
                queue.Enqueue((node.Right, depth + 1));
                parents[node.Right] = node;
            }
        }

        for (int depth = 0; depth < levels.Count; depth++)
        {
            var levelNodes = levels[depth];
            float y = -depth * 200f;

            for (int i = 0; i < levelNodes.Count; i++)
            {
                float x = i * 200f;

                Vector3 pos = new Vector3(x, y, 0);
                positions[levelNodes[i]] = pos;

                GameObject obj = Instantiate(Node, pos, Quaternion.identity);
                obj.GetComponent<NodeVisualize>().SetText(levelNodes[i]);

                if (parents.TryGetValue(levelNodes[i], out var parent))
                    DrawEdge(positions[parent], pos);
            }
        }
    }

    public void PlaceNodeInOrder(TreeNode<TKey, TValue> node, int depth, ref int xIndex, ref Vector3 myPos)
    {
        if (node == null) return;

        Vector3 leftChildPos = Vector3.zero;
        PlaceNodeInOrder(node.Left, depth + 1, ref xIndex, ref leftChildPos);

        myPos = new Vector3(xIndex * 200f, -depth * 200f, 0);
        GameObject obj = Instantiate(Node, myPos, Quaternion.identity);
        obj.GetComponent<NodeVisualize>().SetText(node);
        xIndex++;

        if (node.Left != null)
            DrawEdge(myPos, leftChildPos);

        // 오른쪽 자식
        Vector3 rightChildPos = Vector3.zero;
        PlaceNodeInOrder(node.Right, depth + 1, ref xIndex, ref rightChildPos);

        if (node.Right != null)
            DrawEdge(myPos, rightChildPos);
    }

    private void DrawEdge(Vector3 from, Vector3 to)
    {
        GameObject edgeObj = Instantiate(Edge);
        LineRenderer lr = edgeObj.GetComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, from);
        lr.SetPosition(1, to);
    }
}
