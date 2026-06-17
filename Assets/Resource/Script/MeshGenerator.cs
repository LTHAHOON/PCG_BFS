using UnityEngine;

public class MeshGenerator : MonoBehaviour
{
    [Header("Component")]
    [SerializeField]
    private Material[] _floorMat;

    public void CreateMesh(NodePosition position)
    {
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(position.TL.x, 0f, position.TL.y),
            new Vector3(position.TR.x, 0f, position.TR.y),
            new Vector3(position.BL.x, 0f, position.BL.y),
            new Vector3(position.BR.x, 0f, position.BR.y),
        };

        Vector2[] uvs = new Vector2[vertices.Length];
        for (int i = 0; i < uvs.Length; ++i)
        {
            uvs[i] = new Vector2(vertices[i].x, vertices[i].z);
        }
        int[] triangles = { 0, 1, 2, 2, 1, 3 };

        Mesh mesh = new();
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;

        GameObject floor = new GameObject(position.BL + "Mesh", 
            typeof(MeshFilter), typeof(MeshRenderer));

        floor.transform.SetParent(transform);
        floor.GetComponent<MeshFilter>().mesh = mesh;
        floor.GetComponent<MeshRenderer>().material = _floorMat[Random.Range(0, _floorMat.Length)];
    }

}
