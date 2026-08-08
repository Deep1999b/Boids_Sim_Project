using System;
using UnityEngine;

[Serializable]
public class RaycastResult
{
    public Vector3 direction;
    public bool hit;
    public RaycastHit hitInfo;

    public RaycastResult(Vector3 direction, bool hit, RaycastHit hitInfo)
    {
        this.direction = direction;
        this.hit = hit;
        this.hitInfo = hitInfo;
    }

    public RaycastResult() { }

    public void Fill(Vector3 direction, bool hit, RaycastHit hitinfo)
    {
        this.direction = direction;
        this.hit = hit;
        this.hitInfo = hitinfo;
    }
}

public class Raycaster : MonoBehaviour
{
    [SerializeField] private SpherePointSampler pointSampler;
    [SerializeField] private float rayLength;
    [SerializeField] private bool debug = false;
    [SerializeField] private LayerMask mask;

    public float RayLength => rayLength;
    public LayerMask Mask => mask;

    private Vector3[] points;
    private RaycastResult[] hitResults;
    public RaycastResult[] Hitresults => hitResults;

    private void Start()
    {
        points = new Vector3[pointSampler.GetPointCount()];
        hitResults = new RaycastResult[points.Length];

        for (int i = 0; i < points.Length; i++)
        {
            hitResults[i] = new();
        }
    }

    private void Update()
    {
        pointSampler.GeneratePoints();
        points = pointSampler.GetPoints();

        for (int i = 0; i < pointSampler.GetPointCount(); i++)
        {
            if (debug) Debug.DrawRay(transform.position, points[i] * rayLength, Color.red);
            

            if(Physics.Raycast(transform.position, points[i], out RaycastHit hit, rayLength, mask))
            {
                if(hit.collider != null)
                {
                    if(debug) Debug.DrawRay(transform.position, points[i] * rayLength, Color.green);
                    
                    hitResults[i].Fill(points[i], true, hit);
                }
            }
            else
            {
                hitResults[i].Fill(points[i], false, default);

            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!debug)
            return;

        if (hitResults.Length == 0)
            return;

        Gizmos.color = Color.yellow;

        for (int i = 0; i < hitResults.Length; i++)
        {
            if (hitResults[i].hit)
            {
                Gizmos.DrawSphere(hitResults[i].hitInfo.point, 0.1f);
            }
        }
    }
}
