using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class BinarySpacePartitioning
{
    private DungeonData _data;
    private bool _checkConditions;
    public List<RoomNode> BSP(DungeonData data, bool checkConditions = true)
    {
        _data = data;
        _checkConditions = checkConditions;
        NodePosition rootPos = new NodePosition(new Vector2Int(0, 0), new Vector2Int(_data.Width, _data.Height));

        RoomNode rootNode = new RoomNode(null, rootPos, 0);

        List<RoomNode> result = new();
        result.Add(rootNode);
        Queue<RoomNode> graph = new();
        graph.Enqueue(rootNode);
        int iter = 0;

        while (iter < _data.Iteration && graph.Count > 0)
        {
            ++iter;

            RoomNode curNode = graph.Dequeue();
            SplitSpace(curNode, graph, result);
        }
        return result;
    }

    public enum ELine
    {
        None = -1,
        Horizontal = 0,
        Vertical = 1,
    }

    private int GetSplitPos(int size, int minSize, int corner)
    {
        int range = (size - minSize * 2) / 2;
        int mid = corner + size / 2;

        float splitRatio = _data.SplitRatio;
        int offset = (int)(range * splitRatio);

        int splitPos = Random.Range(mid - offset, mid + offset);

        //예외 처리(splitRatio가 1을 초과할 경우)
        int sizeCheck1 = Mathf.Abs(splitPos - corner);
        int sizeCheck2 = Mathf.Abs(size - sizeCheck1);

        if(sizeCheck1 < minSize || sizeCheck2 < minSize)
        {
            return mid;
        }
        return splitPos;
    }

    private ELine CheckSizeRatio(RoomNode node)
    {
        float ratio = node.Width / node.Height;
        ELine line = ELine.None;

        if (ratio >= _data.HorizontalRatio)
        {
            line = ELine.Vertical;
        }
        else if(ratio < _data.VerticalRatio)
        {
            line = ELine.Horizontal;
        }
        else
        {
            line = (ELine)Random.Range(0, 2);
        }
        return line;
    }

    private void SplitSpace(RoomNode parentNode, Queue<RoomNode> graph, List<RoomNode> nodeList)
    {
        //현재의 노드가 최소 방 크기 보다 클 경우에만 자르기
        bool widthStatus = parentNode.Width >= _data.RoomMinWidth * 2;
        bool heightStatus = parentNode.Height >= _data.RoomMinHeight * 2;

        ELine splitDir = (widthStatus, heightStatus) switch
        {
            (true, true) when _checkConditions => CheckSizeRatio(parentNode),
            (true, true) => (ELine)Random.Range(0, 2),
            (false, true) => ELine.Horizontal,
            (true, false) => ELine.Vertical,
            _ => ELine.None,
        };

        NodePosition curPos = parentNode.Pos;
        int newPos = 0;
        NodePosition pos1 = null;
        NodePosition pos2 = null;

        switch (splitDir)
        {
            case ELine.Horizontal:
                //최소 _data.RoomMinHeight만큼 자르게 하기 위해서 양쪽에 더하고 빼서 그 범위안에서 구한다.
                newPos = _checkConditions ? 
                    GetSplitPos(parentNode.Height, _data.RoomMinHeight, curPos.BL.y) :
                    Random.Range(
                    curPos.BL.y + _data.RoomMinHeight,
                    curPos.TL.y - _data.RoomMinHeight
                    );
                //각각 한 방마다 BL, TR구한다고 생각해보자.
                pos1 = new NodePosition(curPos.BL, new Vector2Int(curPos.BR.x, newPos));
                pos2 = new NodePosition(new Vector2Int(curPos.BL.x, newPos), curPos.TR);
                break;

            case ELine.Vertical:
                newPos = _checkConditions ?
                    GetSplitPos(parentNode.Width, _data.RoomMinWidth, curPos.BL.x) :
                    Random.Range(
                    curPos.BL.x + _data.RoomMinWidth,
                    curPos.BR.x - _data.RoomMinWidth
                    );
                pos1 = new NodePosition(curPos.BL, new Vector2Int(newPos, curPos.TL.y));
                pos2 = new NodePosition(new Vector2Int(newPos, curPos.BL.y), curPos.TR);
                break;

            case ELine.None:
            default:
                return;
        }

        RoomNode node1 = new RoomNode(parentNode, pos1, parentNode.Index + 1);
        RoomNode node2 = new RoomNode(parentNode, pos2, parentNode.Index + 1);

        graph.Enqueue(node1);
        nodeList.Add(node1);

        graph.Enqueue(node2);
        nodeList.Add(node2);
    }
}
