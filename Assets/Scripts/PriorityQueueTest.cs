using UnityEngine;

public class PriorityQueueTest : MonoBehaviour
{
    void Start()
    {
        var pq = new PriorityQueue<string, int>();

        pq.Enqueue("낮음", 5);
        pq.Enqueue("높음", 1);
        pq.Enqueue("중간", 3);
        pq.Enqueue("매우높음", 0);
        pq.Enqueue("매우낮음", 9);

        Debug.Log($"Count: {pq.Count}");
        Debug.Log($"Peek: {pq.Peek()}");

        while (pq.Count > 0)
        {
            Debug.Log($"Dequeue: {pq.Dequeue()}");
        }
    }
}
