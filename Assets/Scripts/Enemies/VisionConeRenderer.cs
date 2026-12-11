using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class VisionConeRenderer : MonoBehaviour
{
    [SerializeField, Min(1)] private int resolution = 60;
    private Color patrolColor = new Color(0.65f, 0.65f, 0.65f, 0.4f);
    [SerializeField] private Color searchColor = new Color(1f, 0.65f, 0.1f, 0.25f);
    [SerializeField] private Color chaseColor = new Color(1f, 0.2f, 0.2f, 0.25f);

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private EnemyAI enemyAI;
    private EnemyVision vision;
    private MeshRenderer coneRenderer;
    private MaterialPropertyBlock colorProperties;
    private Mesh mesh;

    private Vector3[] vertices;
    private int[] triangles;

    private void Start()
    {
        vision = GetComponent<EnemyVision>();
        enemyAI = GetComponentInParent<EnemyAI>();
        coneRenderer = GetComponent<MeshRenderer>();
        coneRenderer.sortingOrder = -1;
        colorProperties = new MaterialPropertyBlock();

        mesh = new Mesh();
        mesh.name = "Vision Cone";
        mesh.MarkDynamic();

        GetComponent<MeshFilter>().mesh = mesh;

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
        UpdateConeColor();
    }

    private void LateUpdate()
    {
        DrawCone();
        UpdateConeColor();
    }


    private void UpdateConeColor()
    {
        if (!coneRenderer.enabled)
            return;

        Color color;

        if (enemyAI != null)
        {
            // Normal vibe coders
            color = enemyAI.CurrentState switch
            {
                EnemyAI.State.Chase => chaseColor,
                EnemyAI.State.Search => searchColor,
                _ => patrolColor
            };
        }
        else
        {
            // Security cameras
            color = vision.CanSeePlayer
                ? chaseColor
                : patrolColor;
        }

        coneRenderer.GetPropertyBlock(colorProperties);
        colorProperties.SetColor(BaseColorId, color);
        coneRenderer.SetPropertyBlock(colorProperties);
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
                vision.BlockingLayers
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