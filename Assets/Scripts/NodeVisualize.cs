using TMPro;
using UnityEngine;

public class NodeVisualize : MonoBehaviour
{
    public TextMeshProUGUI info;

    public void SetText<TKey, TValue>(TreeNode<TKey, TValue> node)
    {
        info.text = $"K:{node.Key}\nV:{node.Value}\nH:{node.Height}";
    }
}
