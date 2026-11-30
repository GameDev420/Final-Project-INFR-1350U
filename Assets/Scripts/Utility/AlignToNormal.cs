using UnityEngine;

public class AlignToNormal : MonoBehaviour
{
    [SerializeField] bool position = true;
    [SerializeField] bool rotation = true;
    [SerializeField] bool localDown = false;
    [Space]
    [SerializeField] Transform multiTargetParent;

    [ContextMenu("Align to Surface")]
    public void Align() => Align(transform, position, rotation, localDown, multiTargetParent);

    public static void Align(Transform transform, bool position = true, bool rotation = true, bool localDown = false, Transform multiTargetParent = null)
    {
        if (multiTargetParent != null)
        {
            foreach (Transform child in multiTargetParent)
            {
                Align(child, position, rotation, localDown, null);
            }
        }
        else
        {
            if (!position && !rotation) return;
            var dir = localDown ? -transform.up : Vector3.down;

            if (Physics.Raycast(transform.position, dir, out var hit))
            {
                if (position) transform.position = hit.point;
                if (rotation) transform.rotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
            }
        }
    }
}
