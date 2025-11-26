//OctreeNode

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
public class OctreeNode : MonoBehaviour
{

    private List<Transform> spheres = new List<Transform>();
    private List<float> radii = new List<float>();
   // private float sphereRadius;
    private int maxDepth;
    private float minSize;
    private int depth;
    private OctreeNode[] children;




    public void Init(List<Transform> sphereTransforms, List<float> sphereRadii, int maxD, float minSz, int currentDepth)
    {
        spheres = sphereTransforms;
       // sphereTransform = sphereT;
        radii = sphereRadii;
        maxDepth = maxD;
        minSize = minSz;
        depth = currentDepth;
    }


    private enum Relation { Outside, Inside, Intersect }

    private Relation CheckRelationToSpheres()
    {
        bool intersectAny = false;
        bool insideAny = false;

        for (int i = 0; i < spheres.Count; i++)
        {
            Transform sphereT = spheres[i];
            float r = radii[i];

            Vector3 center = transform.position;
            Vector3 half = transform.localScale * 0.5f;
            Vector3 spherePos = sphereT.position;

            // Distance minimale au cube
            float sqDist = 0f;
            for (int j = 0; j < 3; j++)
            {
                float v = spherePos[j];
                float min = center[j] - half[j];
                float max = center[j] + half[j];
                if (v < min) sqDist += (min - v) * (min - v);
                else if (v > max) sqDist += (v - max) * (v - max);
            }

            if (sqDist <= r * r)
                intersectAny = true;

            // Vérifie si cube entièrement dedans
            Vector3[] corners = new Vector3[8];
            int idx = 0;
            for (int xi = -1; xi <= 1; xi += 2)
                for (int yi = -1; yi <= 1; yi += 2)
                    for (int zi = -1; zi <= 1; zi += 2)
                        corners[idx++] = center + Vector3.Scale(new Vector3(xi, yi, zi), half);

            bool allInside = true;
            foreach (var corner in corners)
            {
                if ((corner - spherePos).sqrMagnitude > r * r)
                {
                    allInside = false;
                    break;
                }
            }

            if (allInside)
                insideAny = true;
        }

        if (insideAny)
            return Relation.Inside;
        if (intersectAny)
            return Relation.Intersect;
        return Relation.Outside;
    }

    public void SubdivideRecursive()
    {
        Relation rel = CheckRelationToSpheres();




        if (rel == Relation.Outside)
        {
            Destroy(gameObject);
            return;
        }


        if (rel == Relation.Inside || depth >= maxDepth || transform.localScale.x <= minSize)
        {

            return;
        }

       Vector3 childScale = transform.localScale / 2f;
        if (childScale.x < minSize)
            return;
        Subdivide();
    }
    private void Subdivide() {

        //children = new OctreeNode[8];

        Vector3 basePos = transform.position;
        Vector3 baseScale = transform.localScale;
        Vector3 childScale = baseScale / 2f;

        Vector3[] offsets = new Vector3[]
        {
            new Vector3(-1, -1, -1),
            new Vector3(-1, -1,  1),
            new Vector3(-1,  1, -1),
            new Vector3(-1,  1,  1),
            new Vector3( 1, -1, -1),
            new Vector3( 1, -1,  1),
            new Vector3( 1,  1, -1),
            new Vector3( 1,  1,  1),
        };

        GameObject container = new GameObject("Children_Depth_" + (depth + 1));
        container.transform.parent = transform.parent;
        container.transform.localPosition = Vector3.zero;
        List<OctreeNode> childrenNodes = new List<OctreeNode>();

        foreach (Vector3 o in offsets)
        {
            Vector3 childPos = basePos + Vector3.Scale(o, childScale * 0.5f);
            GameObject c = Instantiate(gameObject, childPos, Quaternion.identity, container.transform);
            c.transform.parent = container.transform;
            c.transform.position = childPos;
            c.transform.localScale = childScale;



            //foreach (Transform t in c.transform)
            //{
             //   Destroy(t.gameObject);
            //}

            OctreeNode childNode = c.GetComponent<OctreeNode>();
            //if (childNode != null)
            //{
            childNode.Init(spheres, radii, maxDepth, minSize, depth + 1);
            childrenNodes.Add(childNode);
            foreach (var child in childrenNodes)
            {
                childNode.SubdivideRecursive();
            }
            //}
        }


        Destroy(gameObject);
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(transform.position, transform.localScale);
    }
}