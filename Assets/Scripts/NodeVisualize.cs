using TMPro;
using UnityEngine;

public class NodeVisualize : MonoBehaviour
{
    public TextMeshProUGUI info;

    public void SetText(TreeNode<int, int> node)
    {
        info.text = $"K:{node.Key}\nV:{node.Value}\nH:{node.Height}";
    }
}
