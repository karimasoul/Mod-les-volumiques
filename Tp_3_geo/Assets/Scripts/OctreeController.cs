using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class OctreeController : MonoBehaviour
{
    public GameObject cubePrefab;      
    // public Transform sphereTransform;  
    //public GameObject gameobject;
    //public float sphereRadius = 0.5f;  
    public int maxDepth = 5;           
    public float minSize = 0.05f;


    //public List<Collider> sceneColliders = new List<Collider>();
    //public bool autoFiendAllColliders = false;
    public List<Transform> spheresInScene = new List<Transform>();
    public List<float> radiiInScene = new List<float>();

    private void Start()
    {
       
      //  sphereRadius = sphereTransform.lossyScale.x * 0.5f;
        Build();
    }
    public void Build()
    {
        if (cubePrefab == null )
        {
            Debug.LogError("Assign cubePrefab et sphereTransform dans l'inspecteur.");
            return;
        }

        
        foreach (Transform t in transform) Destroy(t.gameObject);

        
        GameObject root = Instantiate(cubePrefab, transform.position, Quaternion.identity, transform);
        root.transform.localScale = Vector3.one;
        OctreeNode node = root.GetComponent<OctreeNode>();
        node.Init(spheresInScene,radiiInScene, maxDepth, minSize, 0);
        node.SubdivideRecursive();
    }
}