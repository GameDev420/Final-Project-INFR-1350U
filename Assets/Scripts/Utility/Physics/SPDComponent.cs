using UnityEngine;
using Assets.Scripts.Utility.Physics;

public class SPDComponent : MonoBehaviour
{
    [SerializeField] float positionKD = 10.0f;
    [SerializeField] float positionKP = 100.0f;
    [SerializeField] float massMultiplier = 1.0f;
    [Space]
    [SerializeField] float rotationKD = 10.0f;
    [SerializeField] float rotationKP = 100.0f;
    [SerializeField] Transform target;
    [SerializeField] Rigidbody body;
    SPDVector3CalculatorV2 spdPositionCalculator;
    SPDQuaternionCalculatorV2 spdQuaternionCalculator;

    private void Awake()
    {
        spdPositionCalculator = new()
        {
            dt = Time.fixedDeltaTime,
            kd = positionKD,
            kp = positionKP,
            mass = body.mass * massMultiplier
        };
        spdQuaternionCalculator = new()
        {
            dt = Time.fixedDeltaTime,
            kd = rotationKD,
            kp = rotationKP,
            inertiaTensor = body.inertiaTensor,
            body_intertiaTensorRotation_dyn = body.inertiaTensorRotation
        };
    }

    private void OnValidate()
    {
        spdPositionCalculator = new SPDVector3CalculatorV2()
        {
            dt = Time.fixedDeltaTime,
            kd = positionKD,
            kp = positionKP,
            mass = body.mass * massMultiplier
        };
        spdQuaternionCalculator = new()
        {
            dt = Time.fixedDeltaTime,
            kd = rotationKD,
            kp = rotationKP,
            inertiaTensor = body.inertiaTensor,
            body_intertiaTensorRotation_dyn = body.inertiaTensorRotation
        };
    }

    private void FixedUpdate()
    {
        body.AddForce(-body.GetAccumulatedForce());
        body.AddTorque(-body.GetAccumulatedTorque());

        body.AddForce(spdPositionCalculator.ComputSPDForce(body.position, body.linearVelocity, target.position, Vector3.zero));
        body.AddTorque(spdQuaternionCalculator.ComputSPDTorque(body.rotation, body.angularVelocity, target.rotation, Vector3.zero));
    }
}
