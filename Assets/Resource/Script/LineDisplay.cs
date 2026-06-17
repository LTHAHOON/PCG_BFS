using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineDisplay : MonoBehaviour
{
    [Header("Line Setting")]
    [SerializeField] 
    private float _width;
    [SerializeField] 
    private Material _lineMat;

    public void DisplayLine(RoomNode rootNode)
    {
        Queue<RoomNode> queue = new Queue<RoomNode>();
        queue.Enqueue(rootNode);

        while (queue.Count > 0)
        {
            BSP_Node node = queue.Dequeue();

            LineRenderer lineRenderer = new GameObject($"Room{node.Index}").AddComponent<LineRenderer>();
            lineRenderer.transform.SetParent(transform);
            lineRenderer.positionCount = 5;
            lineRenderer.startWidth = lineRenderer.endWidth = _width;
            lineRenderer.material = _lineMat;

            Vector2Int[] posArr = node.Pos.GetPositionArray();
            for (var i = 0; i < posArr.Length + 1; ++i)
            {
                var cur = posArr[i % posArr.Length];
                lineRenderer.SetPosition(i, new Vector3(cur.x, 0, cur.y));
            }

            foreach (BSP_Node child in node.ChildNode)
            {
                queue.Enqueue((RoomNode)child);
            }
        }
        
    }
    public void ClearLine()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }
}