using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RoomGenerator : MonoBehaviour
{
    [SerializeField]
    private MeshGenerator _meshGenerator;

    private Vector2Int _offset;
    private float _minBLWeight;
    private float _maxTRWeight;

    public void GenerateRoom(List<RoomNode> leafNode, DungeonData data)
    {
        _offset = data.Offset;
        _minBLWeight = data.BottomLeftWeight;
        _maxTRWeight = data.TopRightWeight;

        foreach(RoomNode roomNode in leafNode)
        {
            CreateRoomSpace(roomNode);
            //RoomPosition을 활용해 방 메쉬를 생성한다.  
            _meshGenerator.CreateMesh(roomNode.RoomPosition);
        }
    }

    /// <summary>
    /// 바닥 만드는 함수
    /// </summary>
    private void CreateRoomSpace(RoomNode node)
    {
        NodePosition curPos = node.Pos;

        //오프셋으로 BL과 TR 내부 경계 좌표를 구한다
        Vector2Int minBL = new Vector2Int(curPos.BL.x + _offset.x, curPos.BL.y + _offset.y);
        Vector2Int maxTR = new Vector2Int(curPos.TR.x - _offset.x, curPos.TR.y - _offset.y);

        //방의 크기를 구한다.
        int roomWidth = maxTR.x - minBL.x;
        int roomHeight = maxTR.y - minBL.y;

        //BL 방 위치를 구하기 위해 내부 경계 좌표한에서 랜덤으로 구한다. (단, 크기는 너무 작으면 안되기 때문에 임계값을 더해준다.)
        int roomBL_X = Random.Range(minBL.x, minBL.x + (int)(roomWidth * _minBLWeight));
        int roomBL_Y = Random.Range(minBL.y, minBL.y + (int)(roomHeight * _minBLWeight));
        Vector2Int roomBL = new Vector2Int(roomBL_X, roomBL_Y);

        //BL 방 위치를 기준으로 임계값을 더해 최소 위치를 구해준다.
        int minTR_X = roomBL.x + (int)(roomWidth * _maxTRWeight);
        int minTR_Y = roomBL.y + (int)(roomHeight * _maxTRWeight);

        //TR 방 위치는 BL과 다르게 max가 정해져 있기 때문에 다음과 같이 랜덤으로 구해준다.
        int roomTR_X = Random.Range(minTR_X, maxTR.x);
        int roomTR_Y = Random.Range(minTR_Y, maxTR.y);
        Vector2Int roomTR = new Vector2Int(roomTR_X, roomTR_Y);

        //마지막으로 NodePosition 객체에 초기화하고 RoomNode 객체에 참조시켜준다.
        node.AddRoomPosition(new NodePosition(roomBL, roomTR));
    }
}
