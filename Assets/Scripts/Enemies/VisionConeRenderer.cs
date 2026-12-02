using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class VisionConeRenderer : MonoBehaviour
{
    [SerializeField, Min(1)] private int resolution = 60;

    private EnemyVision vision;
    private Mesh mesh;

    private Vector3[] vertices;
    private int[] triangles;

    private void Start()
    {
        vision = GetComponent<EnemyVision>();

        mesh = new Mesh();
        mesh.name = "Vision Cone";
        mesh.MarkDynamic();

        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshRenderer>().sortingOrder = -1;

        vertices = new Vector3[resolution + 2];
        triangles = new int[resolution * 3];

        for (int i = 0; i < resolution; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        DrawCone();
        mesh.triangles = triangles;
    }

    private void LateUpdate()
    {
        DrawCone();
    }

    private void DrawCone()
    {
        vertices[0] = Vector3.zero;

        int segments = vertices.Length - 2;

        for (int i = 0; i <= segments; i++)
        {
            float angle = -vision.ViewAngle / 2f
                + vision.ViewAngle * i / segments;

            float radians = angle * Mathf.Deg2Rad;

            Vector3 localDirection = new Vector3(
                Mathf.Sin(radians),
                Mathf.Cos(radians),
                0
            );

            Vector2 worldDirection =
                transform.TransformDirection(localDirection);

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                worldDirection,
                vision.ViewDistance,
                vision.ObstacleLayer
            );

            float distance = hit.collider != null
                ? hit.distance
                : vision.ViewDistance;

            Vector3 worldPoint = transform.position
                + (Vector3)worldDirection * distance;

            vertices[i + 1] =
                transform.InverseTransformPoint(worldPoint);
        }

        mesh.vertices = vertices;
        mesh.RecalculateBounds();
    }

    private void OnDestroy()
    {
        Destroy(mesh);
    }
}