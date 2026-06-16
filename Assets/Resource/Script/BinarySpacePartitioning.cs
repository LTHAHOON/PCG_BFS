using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BinarySpacePartitioning
{
    private DungeonData _data;

    public List<RoomNode> BSP(DungeonData data)
    {
        _data = data;

        NodePosition rootPos = new NodePosition(new Vector2Int(0, 0),
                                       new Vector2Int(_data.Width, _data.Height));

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

    private void SplitSpace(RoomNode node, Queue<RoomNode> graph, List<RoomNode> nodeList)
    {
        //현재의 노드가 최소 방 크기 보다 클 경우에만 자르기
        bool widthStatus = node.Width >= _data.RoomMinWidth * 2;
        bool heightStatus = node.Height >= _data.RoomMinHeight * 2;

        ELine splitDir = (widthStatus, heightStatus) switch
        {
            (true, true) => (ELine)Random.Range(0, 2),
            (false, true) => ELine.Horizontal,
            (true, false) => ELine.Vertical,
            _ => ELine.None,
        };

        NodePosition curPos = node.Pos;
        int newPos = 0;
        NodePosition pos1 = null;
        NodePosition pos2 = null;

        switch (splitDir)
        {
            case ELine.Horizontal:
                newPos = Random.Range(
                    curPos.BL.y + _data.RoomMinHeight,
                    curPos.TL.y - _data.RoomMinHeight
                    );
                //각각 한 방마다 BL, TR구한다고 생각해보자.
                pos1 = new NodePosition(curPos.BL, new Vector2Int(curPos.BR.x, newPos));
                pos2 = new NodePosition(new Vector2Int(curPos.BL.x, newPos), curPos.TR);
                break;

            case ELine.Vertical:
                newPos = Random.Range(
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

        RoomNode node1 = new RoomNode(node, pos1, node.Index + 1);
        RoomNode node2 = new RoomNode(node, pos2, node.Index + 1);

        graph.Enqueue(node1);
        nodeList.Add(node1);

        graph.Enqueue(node2);
        nodeList.Add(node2);
    }
}
