using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class DungeonGenerator : MonoBehaviour
{
    [Header("Create Setting")]
    [SerializeField]
    private DungeonData _dungeonData;

    private List<RoomNode> _roomNodeList;
    private void Start()
    {
        GenerateDungeon();
    }

    private void Update()
    {
        if(Keyboard.current.spaceKey.isPressed)
        {
            //GetComponent<LineDisplay>().ClearLine();
            GenerateDungeon();
        }
    }

    private void GenerateDungeon()
    {
        BinarySpacePartitioning bsp = new();
        _roomNodeList = bsp.BSP(_dungeonData);
        GetComponent<LineDisplay>().DisplayLine(_roomNodeList[0]);
    }
}
