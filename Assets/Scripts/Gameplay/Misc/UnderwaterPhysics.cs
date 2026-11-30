using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class UnderwaterPhysics : MonoBehaviour
{
    [SerializeField] private float buoyancyForce = 10f;
    Rigidbody rb;
    bool isUnderwater = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Utility.UnderwaterTag)) isUnderwater = true;
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(Utility.UnderwaterTag)) isUnderwater = false;
    }

    private void FixedUpdate()
    {
        if (isUnderwater) rb.AddForce(Vector3.up * buoyancyForce, ForceMode.Acceleration);
    }
}
