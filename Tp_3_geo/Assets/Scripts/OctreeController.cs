using System.Collections.Generic;
using UnityEngine;

public class OctreeController : MonoBehaviour
{
    public GameObject cubePrefab;
    public int maxDepth = 5;
    public float minSize = 0.05f;

    public float rootSize = 4f;        
    [Range(0.01f, 1f)]
    public float resolution = 0.05f;   


    public List<Transform> spheresInScene = new List<Transform>();
    public List<float> radiiInScene = new List<float>();

    public MergeOperator mergeMode = MergeOperator.Union;

    private void Start()
    {
        Build();
    }

    public void Build()
    {
        if (cubePrefab == null)
        {
            Debug.LogError("[OctreeController] cubePrefab manquant");
            return;
        }

        if (spheresInScene == null || spheresInScene.Count == 0)
        {
            Debug.LogError("[OctreeController] Aucune sphère assignée");
            return;
        }

        if (spheresInScene.Count != radiiInScene.Count)
        {
            Debug.LogError("[OctreeController] spheresInScene.Count != radiiInScene.Count");
            return;
        }

        foreach (Transform t in transform)
            Destroy(t.gameObject);

        GameObject root = Instantiate(cubePrefab, transform);
        root.transform.position = transform.position;
        root.transform.localScale = Vector3.one * rootSize;

        OctreeNode node = root.GetComponent<OctreeNode>();
        if (node == null) node = root.AddComponent<OctreeNode>();

        
        node.Init(spheresInScene, radiiInScene, maxDepth, resolution, 0, mergeMode);
        node.SubdivideRecursive();


        Debug.Log("[OctreeController] Build terminé");
    }
}
