using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class UnderwaterPhysics : MonoBehaviour
{
    [SerializeField] float appxMaxHeight = 2.0f;
    [SerializeField] float buoyancyForce = 10f;
    [SerializeField] float underwaterDamping = 0.5f;
    [SerializeField] float underwaterAngularDamping = 0.5f;
    [SerializeField] float underwaterGravityMultiplier = 0.28f;
    [SerializeField] float initialVelocityMultiplier = 0.6f;
    [SerializeField] float initialAngularVelocityMultiplier = 0.97f;
    Rigidbody rb;
    bool isUnderwater = false;
    float initDamping, initAngularDamping;
    bool initUseGravity;
    Collider[] colliders;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        initDamping = rb.linearDamping;
        initAngularDamping = rb.angularDamping;
        initUseGravity = rb.useGravity;

        colliders = GetComponentsInChildren<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Utility.UnderwaterTag)) SetUnderwater(true);
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(Utility.UnderwaterTag)) SetUnderwater(false);
    }

    void FixedUpdate()
    {
        if (isUnderwater)
        {
            var closestPoint = GetClosestPointOnColliders(transform.position + Vector3.up * Mathf.Abs(appxMaxHeight));

            // Pretty sure accel. already accounts for FixedDeltaTime
            rb.AddForceAtPosition(buoyancyForce * rb.mass * Vector3.up, closestPoint, ForceMode.Acceleration);

            if (underwaterGravityMultiplier != 0.0f) rb.AddRelativeForce(underwaterGravityMultiplier * rb.mass * Physics.gravity, ForceMode.Acceleration);
        }
    }

    void SetUnderwater(bool value)
    {
        if (isUnderwater == value) return;

        isUnderwater = value;
        if (isUnderwater)
        {
            rb.linearDamping = underwaterDamping;
            rb.angularDamping = underwaterAngularDamping;
            rb.useGravity = false; // We apply our own gravity

            rb.linearVelocity *= initialVelocityMultiplier;
            rb.angularVelocity *= initialAngularVelocityMultiplier;
        }
        else
        {
            rb.linearDamping = initDamping;
            rb.angularDamping = initAngularDamping;
            rb.useGravity = initUseGravity;
        }
    }

    Vector3 GetClosestPointOnColliders(Vector3 point)
    {
        var closestPoint = point;
        var closestDistance = float.MaxValue; // squared
        for (int i = 0; i < colliders.Length; i++)
        {
            var colliderPoint = colliders[i].ClosestPointOnBounds(point);
            var distance = (colliderPoint - point).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPoint = colliderPoint;
            }
        }
        return closestPoint;
    }
}
