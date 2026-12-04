using UnityEngine;

public class AlignToNormal : MonoBehaviour
{
    [Tooltip("ONLY works if a mesh filter is attached to the object.")]
    [SerializeField] bool useMeshBounds = false;
    [Space]
    [SerializeField] bool position = true;
    [SerializeField] bool rotation = true;
    [SerializeField] bool localDown = false;
    [Space]
    [SerializeField] Transform multiTargetParent;

    [ContextMenu("Align to Surface")]
    public void Align() => Align(transform, position, rotation, localDown, useMeshBounds, multiTargetParent);

    public static void Align(Transform transform, bool position = true, bool rotation = true, bool localDown = false, bool useMeshBounds = false, Transform multiTargetParent = null)
    {
        if (multiTargetParent != null)
        {
            foreach (Transform child in multiTargetParent)
            {
                Align(child, position, rotation, localDown, useMeshBounds, null);
            }
        }
        else
        {
            if (!position && !rotation) return;
            var dir = localDown ? -transform.up : Vector3.down;

            var rayPos = transform.position;

            if (useMeshBounds)
            {
                var meshFilter = transform.GetComponentInChildren<MeshFilter>();
                
                if (meshFilter != null) rayPos = transform.TransformPoint(-meshFilter.sharedMesh.bounds.center);
            }

            if (Physics.Raycast(rayPos, dir, out var hit))
            {
                if (position) transform.position = hit.point;
                if (rotation) transform.rotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
            }
        }
    }
}
