using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class Billboard : MonoBehaviour
{
    [SerializeField] bool lookAt = false;
    Camera cam;
    MeshRenderer meshRenderer;

    void Awake()
    {
        cam = Camera.main;
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void LateUpdate()
    {
        if (!meshRenderer.enabled) return;

        if (lookAt) transform.LookAt(transform.position + cam.transform.rotation * Vector3.forward, cam.transform.rotation * Vector3.up);
        else transform.rotation = cam.transform.rotation;
    }
}
