using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BSP_Node
{
    public BSP_Node ParentNode;
    public List<BSP_Node> ChildNode;

    public NodePosition Pos;
    public int Index;

    public BSP_Node(BSP_Node parent)
    {
        ParentNode = parent;
        ChildNode = new List<BSP_Node>();

        ParentNode?.AddChildNode(this);
    }

    public void AddChildNode(BSP_Node childNode)
    {
        ChildNode?.Add(childNode);
    }
}

public class RoomNode : BSP_Node
{
    public int Width => Mathf.Abs(Pos.BR.x - Pos.BL.x);
    public int Height => Mathf.Abs(Pos.TR.y - Pos.BR.y);
    public NodePosition RoomPosition { get; private set; }
    public RoomNode(BSP_Node parent, NodePosition position, int index) : base(parent)
    {
        Pos = position;
        Index = index;
        RoomPosition = null;
    }
    public void AddRoomPosition(NodePosition position)
    {
        RoomPosition = position;
    }
}