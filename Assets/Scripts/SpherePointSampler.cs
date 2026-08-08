using UnityEngine;

public class SpherePointSampler : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int pointCount = 500;
    [SerializeField] private float pointScale = 0.15f;
    [SerializeField] private float coneAngle = 90;


    [Header("Debug"), Space]
    [SerializeField] private bool debug = true;

    private Vector3[] pointPositions;
    private float goldenAngle = Mathf.PI * (3f - Mathf.Sqrt(5f));
    private Quaternion rotation;

    private void Awake()
    {
        pointPositions = new Vector3[pointCount];
    }

    public void GeneratePoints()
    {
        rotation = Quaternion.FromToRotation(Vector3.up, transform.forward);

        for (int i = 0; i < pointCount; i++)
        {
            // t goes from 0 to 1
            float t = (float)i / (pointCount - 1);

            float minY = Mathf.Cos(coneAngle * Mathf.Deg2Rad);

            float Y = Mathf.Lerp(1f, minY, t);


            float inclination = Mathf.Acos(Y);

            // Rotate around the sphere
            float azimuth = goldenAngle * i;

            // Convert spherical coordinates to Cartesian coordinates
            float x = Mathf.Sin(inclination) * Mathf.Cos(azimuth);
            float y = Mathf.Cos(inclination);
            float z = Mathf.Sin(inclination) * Mathf.Sin(azimuth);

            Vector3 direction = rotation * new Vector3(x, y, z);
            pointPositions[i] = direction.normalized;
        }
    }

    public Vector3[] GetPoints() => pointPositions;
    public int GetPointCount() => pointCount;

    private void OnDrawGizmos()
    {
        if(!debug) return;

        if (pointPositions == null || pointPositions.Length == 0)
        {
            return;
        }

        for (int i = 0; i < pointCount; i++)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(pointPositions[i], pointScale);

            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, pointPositions[i]);
        }
    }
}
