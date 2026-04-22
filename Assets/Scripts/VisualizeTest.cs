using UnityEngine;
using Random = UnityEngine.Random;

public class VisualizeTest : BinarySearchTreeVisualize<int, int>
{
    public enum Order
    {
        Pow,
        LevelOrder,
        InOder,
    }

    public Order order = Order.Pow;

    public int Count = 10;

    public BinarySearchTree<int, int> bst;

    private void Start()
    {
        bst = new BinarySearchTree<int, int>();

        for (int i = 0; i < Count; i++)
        {
            int randomKey = Random.Range(100, 300);
            int randomValue = Random.Range(100, 400);

            if (bst.ContainsKey(randomKey)) continue;

            bst.Add(randomKey, randomValue);
        }

        switch (order)
        {
            case Order.Pow:
                int height = bst.Root == null ? 0 : bst.Root.Height;
                float xOffset = 70f * Mathf.Pow(2, height - 1);
                PlaceNodePow(bst.Root, 0, 0, xOffset);
                break;
            case Order.LevelOrder:
                PlaceNodeLevelOrder(bst.Root);
                break;
            case Order.InOder:
                int xIndex = 0;
                Vector3 rootPos = Vector3.zero;
                PlaceNodeInOrder(bst.Root, 0, ref xIndex, ref rootPos);
                break;
        }
    }
}
