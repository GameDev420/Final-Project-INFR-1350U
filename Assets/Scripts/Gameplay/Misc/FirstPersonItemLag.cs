using UnityEngine;
using Assets.Scripts.Utility;

public class FirstPersonItemLag : MonoBehaviour
{
    public enum InterpolationMode { SmoothDamp, Linear };

    [Header("General")]
    [SerializeField] InterpolationMode interpolationMode;
    [SerializeField] Transform target;

    [Header("Linear Interpolation")]
    [SerializeField] float lerpSpeed = 5.0f;

    [Header("Smooth Damp")]
    [SerializeField] SmoothedValueConfig positionSmoothConfig = new() { SmoothTime = 0.1f, MaxSmoothSpeed = Mathf.Infinity };
    SmoothedVector3 smoothedPosition;
    Vector3 initPosOffset;
    Vector3 prevTargetPos;

#if UNITY_EDITOR
    void OnValidate()
    {
        smoothedPosition = new()
        {
            Config = positionSmoothConfig,
            SmoothedValue = smoothedPosition != null ? smoothedPosition.SmoothedValue : transform.position,
            TargetValue = smoothedPosition != null ? smoothedPosition.TargetValue : transform.position
        };
    }
#endif

    void Awake()
    {
        smoothedPosition = new()
        {
            Config = positionSmoothConfig,
            SmoothedValue = target.position,
            TargetValue = target.position
        };

        initPosOffset = target.position - transform.position;
    }

    void LateUpdate()
    {
        // I'm too tired to figure this out
        var targetDelta = target.position - prevTargetPos;
        var worldTarget = transform.TransformPoint(initPosOffset) - targetDelta;
        //var worldTarget = transform.TransformPoint(initPosOffset);

        switch (interpolationMode)
        {
            case InterpolationMode.SmoothDamp:
                smoothedPosition.SmoothedValue = target.position;
                smoothedPosition.TargetValue = worldTarget;
                smoothedPosition.Smooth(Time.deltaTime);

                target.position = smoothedPosition.SmoothedValue = smoothedPosition.SmoothedValue;
                break;
            case InterpolationMode.Linear:
                target.position = Vector3.Lerp(target.position, worldTarget, lerpSpeed * Time.deltaTime);
                break;
        }

        prevTargetPos = target.position;
    }
}
