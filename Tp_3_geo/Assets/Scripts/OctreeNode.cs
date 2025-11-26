using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
public class OctreeNode : MonoBehaviour
{
    private List<Transform> spheres;
    private List<float> radii;
    private int maxDepth;
    private float minSize;
    private int depth;
    private MergeOperator mergeMode;
    public bool isRelevant = false; 


    private enum Relation { Outside, Inside, Intersect }

    public float potential = 0f;               
    public static float displayThreshold = 0.5f;

    public void Init(
        List<Transform> sphereTransforms,
        List<float> sphereRadii,
        int maxD, float minSz, int currentDepth,
        MergeOperator mode)
    {
        spheres = sphereTransforms;
        radii = sphereRadii;
        maxDepth = maxD;
        minSize = minSz;
        depth = currentDepth;
        mergeMode = mode;

        potential= 1f;
    }



    //private enum Relation { Outside, Intersect, Inside }

    private Relation CheckRelationToSpheres()
    {
        Relation rel = Relation.Outside;
        int count = spheres.Count;

        bool anyIntersect = false;
        bool allInside = true;

        Vector3 center = transform.position;
        Vector3 half = transform.localScale * 0.5f;

        // corners du cube
        Vector3[] corners = new Vector3[8];
        int id = 0;
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                    corners[id++] = center + Vector3.Scale(new Vector3(x, y, z), half);

        int spheresTouching = 0;    // pour l intersection

        // test sphère cube
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = spheres[i].position;
            float r = radii[i];
            float r2 = r * r;

            // cube - sphère
            float sqDist = 0f;
            for (int a = 0; a < 3; a++)
            {
                float v = pos[a];
                float mn = center[a] - half[a];
                float mx = center[a] + half[a];

                if (v < mn) sqDist += (mn - v) * (mn - v);
                else if (v > mx) sqDist += (v - mx) * (v - mx);
            }

            bool intersect = sqDist <= r2;
            if (intersect)
            {
                anyIntersect = true;
                spheresTouching++;
            }

            // test inside
            foreach (var c in corners)
            {
                if ((c - pos).sqrMagnitude > r2)
                {
                    allInside = false;
                    break;
                }
            }
        }


        isRelevant = anyIntersect || allInside;

        if (potential < displayThreshold)
            return Relation.Outside;

        
        //  UNION 
        if (mergeMode == MergeOperator.Union)
        {
            if (allInside) return Relation.Inside;
            if (anyIntersect) return Relation.Intersect;
            return Relation.Outside;
        }

        // INTERSECTION 
        else 
        {
            if (spheresTouching == count)
            {
                if (allInside) return Relation.Inside;
                return Relation.Intersect;
            }

            return Relation.Outside;
        }
    }


    public void SubdivideRecursive()
    {
        Relation rel = CheckRelationToSpheres();

        Debug.Log($"[OctreeNode] depth={depth} pos={transform.position} scale={transform.localScale.x} relation={rel}");

        if (rel == Relation.Outside)
        {
            Debug.Log($"[OctreeNode] Destroying node at {transform.position} (Outside)");
            //Destroy(gameObject);
            //gameObject.SetActive(false);
            GetComponent<MeshRenderer>().enabled = false;
            return;
        }

        if (rel == Relation.Inside || depth >= maxDepth || transform.localScale.x <= minSize)
        {
            Debug.Log($"[OctreeNode] Leaf at depth={depth} pos={transform.position} scale={transform.localScale.x}");
            return;
        }

        Vector3 childScale = transform.localScale / 2f;
        if (childScale.x < minSize)
        {
            Debug.Log($"[OctreeNode] Child scale < minSize -> stop at depth={depth}");
            return;
        }

        Subdivide();
    }

    private void Subdivide()
    {
        Vector3 basePos = transform.position;
        Vector3 baseScale = transform.localScale;
        Vector3 childScale = baseScale / 2f;

        GameObject container = new GameObject("Children_Depth_" + (depth + 1));
        container.transform.parent = transform.parent;
        container.transform.localPosition = Vector3.zero;

        Vector3[] offsets = new Vector3[]
        {
            new Vector3(-1,-1,-1),
            new Vector3(-1,-1, 1),
            new Vector3(-1, 1,-1),
            new Vector3(-1, 1, 1),
            new Vector3( 1,-1,-1),
            new Vector3( 1,-1, 1),
            new Vector3( 1, 1,-1),
            new Vector3( 1, 1, 1),
        };

        foreach (var o in offsets)
        {
            Vector3 pos = basePos + Vector3.Scale(o, childScale * 0.5f);

            GameObject c = Instantiate(gameObject, pos, Quaternion.identity, container.transform);
            c.transform.localScale = childScale;

            OctreeNode n = c.GetComponent<OctreeNode>();
            if (n == null) n = c.AddComponent<OctreeNode>();
            n.Init(spheres, radii, maxDepth, minSize, depth + 1, mergeMode);
            n.SubdivideRecursive();
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, transform.localScale);
    }
}
