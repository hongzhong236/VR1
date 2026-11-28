using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
static class RepairCylinderCollider
{
    static RepairCylinderCollider()
    {
        EditorApplication.delayCall += RepairOpenScenes;
    }

    static void RepairOpenScenes()
    {
        foreach (var collider in Object.FindObjectsOfType<MeshCollider>())
        {
            if (collider.sharedMesh != null && collider.sharedMesh.name == "Cylinder" && collider.convex)
            {
                collider.convex = false;
                EditorUtility.SetDirty(collider);
            }
        }
    }
}
