using UnityEngine;

[CreateAssetMenu(fileName = "DungeonData", menuName = "PCG/DungeonData")]
public class DungeonData : ScriptableObject
{
    [SerializeField]
    private int _width;
    [SerializeField]
    private int _height;
    [SerializeField]
    private int _roomMinWidth;
    [SerializeField]
    private int _roomMinHeight;
    [SerializeField]
    private int _iteration;
    [SerializeField]
    private Vector2Int _offset;
    [SerializeField]
    private float _bottomLeftWeight;
    [SerializeField]
    private float _topRightWeight;
    [SerializeField]
    private float _horizontalRatio;
    [SerializeField]
    private float _verticalRatio;
    [SerializeField]
    private float _splitRatio;

    public float SplitRatio => _splitRatio;
    public float HorizontalRatio => _horizontalRatio;
    public float VerticalRatio => _verticalRatio;
    public float BottomLeftWeight => _bottomLeftWeight;
    public float TopRightWeight => _topRightWeight;   
    public Vector2Int Offset => _offset;
    public int Width => _width;
    public int Height => _height;
    public int RoomMinWidth => _roomMinWidth;
    public int RoomMinHeight => _roomMinHeight;
    public int Iteration => _iteration;
}
