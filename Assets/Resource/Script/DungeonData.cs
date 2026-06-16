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

    public int Width => _width;
    public int Height => _height;
    public int RoomMinWidth => _roomMinWidth;
    public int RoomMinHeight => _roomMinHeight;
    public int Iteration => _iteration;
}
