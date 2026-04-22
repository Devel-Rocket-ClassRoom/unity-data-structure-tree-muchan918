using UnityEngine;

public class BinarySearchTreeVisualize : MonoBehaviour
{
    public enum Order
    {
        Pow,
        LevelOrder,
        InOder,
    }

    public GameObject Node;
    public GameObject Edge;
    public int Count = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var bst = new BinarySearchTree<int, int>();

        for (int i = 0; i < Count; i++)
        {
            int randomKey = Random.Range(100, 300);
            int randomValue = Random.Range(100, 400);

            if (bst.ContainsKey(randomKey)) continue;

            bst.Add(randomKey, randomValue);
        }

        int height = bst.Root == null ? 0 : bst.Root.Height;
        float xOffset = 100f * Mathf.Pow(2, height - 1);

        PlaceNodePow(bst.Root, 0, 0, xOffset);
    }

    public void PlaceNodePow(TreeNode<int, int> node, float x, float y, float xOffset)
    {
        if (node == null) return;

        GameObject obj = Instantiate(Node, new Vector3(x, y, 0), Quaternion.identity);
        obj.GetComponent<NodeVisualize>().SetText(node);

        PlaceNodePow(node.Left, x - xOffset, y - 100f, xOffset / 2);
        PlaceNodePow(node.Right, x + xOffset, y - 100f, xOffset / 2);
    }
}
