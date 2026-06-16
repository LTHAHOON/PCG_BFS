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
            var node = queue.Dequeue();

            var obj = new GameObject($"Room{node.Index}").AddComponent<LineRenderer>();
            obj.transform.SetParent(transform);
            obj.positionCount = 5;
            obj.startWidth = obj.endWidth = _width;
            obj.material = _lineMat;

            var posArr = node.Pos.GetPositionArray();
            for (var i = 0; i < posArr.Length + 1; ++i)
            {
                var cur = posArr[i % posArr.Length];
                obj.SetPosition(i, new Vector3(cur.x, 0, cur.y));
            }

            foreach (var child in node.ChildNode)
            {
                queue.Enqueue((RoomNode)child);
            }
        }
    }
    public void ClearLine()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i));
        }
    }
}