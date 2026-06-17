using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    [Header("Create Setting")]
    [SerializeField]
    private DungeonData _dungeonData;
    [SerializeField]
    private RoomGenerator _roomGenerator;

    private List<RoomNode> _roomNodeList;
    private void Start()
    {
        GenerateDungeon();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            GetComponent<LineDisplay>().ClearLine();
            GenerateDungeon();
        }
    }

    private List<RoomNode> GetAllLeafNode()
    {
        List<RoomNode> leafNodes = new();
        Queue<RoomNode> queue = new Queue<RoomNode>();
        queue.Enqueue(_roomNodeList[0]);

        while( queue.Count > 0 )
        {
            RoomNode node = queue.Dequeue();

            if(node.ChildNode.Count <= 0)
            {
                leafNodes.Add(node);
                continue;
            }

            for(int i = 0; i < node.ChildNode.Count; i++)
            {
                queue.Enqueue((RoomNode)node.ChildNode[i]);
            }
        }
        return leafNodes;
    }

    private void GenerateDungeon()
    {
        BinarySpacePartitioning bsp = new();
        _roomNodeList = bsp.BSP(_dungeonData);
       // GetComponent<LineDisplay>().DisplayLine(_roomNodeList[0]);
        List<RoomNode> leafNodes = GetAllLeafNode();
        _roomGenerator.GenerateRoom(leafNodes, _dungeonData);
    }
}
