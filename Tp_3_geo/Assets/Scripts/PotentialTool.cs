using UnityEngine;

public class PotentialTool : MonoBehaviour
{
    public float radius = 1f;      
    public float strength = 0.1f;  
    public bool adding = true;     

    private void Update()
    {
        

        
        OctreeNode[] nodes = FindObjectsOfType<OctreeNode>();
        foreach (var node in nodes)
        {
            if (!node.isRelevant) continue; 
            // distance entre la sphère et le centre du cube
            float dist = Vector3.Distance(transform.position, node.transform.position);
            if (dist < radius + node.transform.localScale.x * 0.5f)
            {
                node.potential += adding ? strength : -strength;
                node.potential = Mathf.Clamp01(node.potential); // potential reste entre 0 et 1

                
                var mr = node.GetComponent<MeshRenderer>();
                if (mr != null)
                    mr.enabled = (node.potential >= OctreeNode.displayThreshold);
               
            }
        }
    }
}
