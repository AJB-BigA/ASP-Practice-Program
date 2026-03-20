using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class SplineCameraFollower : MonoBehaviour
{
    [Header("Spline")]
    [SerializeField] SplineContainer splineContainer;

    [Header("Movement")]
    [SerializeField] Movement player;
    [SerializeField] bool loop = true;

    [Header("Offset")]
    [SerializeField] Vector3 positionOffset = Vector3.zero;   // e.g. (0, 0.5f, 0) to ride slightly above centre
    [SerializeField] bool lookAlongTangent = true;
    [SerializeField] float rollSmoothing = 5f;                // how quickly camera roll matches spline up-vector

    float _t;   // normalised position along spline [0, 1]

    void Start()
    {
        if (player == null)
            player = FindAnyObjectByType<Movement>();
    }

    void Update()
    {
        if (splineContainer == null || player == null) return;

        var spline = splineContainer.Spline;
        float length = spline.GetLength();
        if (length <= 0f) return;

        // Advance t by world-space speed
        float tDelta = player.speed / length * Time.deltaTime;
        _t += tDelta;

        if (loop)
            _t %= 1f;
        else
            _t = Mathf.Clamp01(_t);

        // Sample position, tangent, and up from the spline
        SplineUtility.Evaluate(spline, _t, out float3 splinePos, out float3 tangent, out float3 up);

        Vector3 worldPos = splineContainer.transform.TransformPoint((Vector3)splinePos);
        Vector3 worldFwd = splineContainer.transform.TransformDirection((Vector3)tangent).normalized;
        Vector3 worldUp  = splineContainer.transform.TransformDirection((Vector3)up).normalized;

        // Apply local offset in spline-frame
        if (positionOffset != Vector3.zero)
        {
            Vector3 right = Vector3.Cross(worldFwd, worldUp);
            worldPos += right    * positionOffset.x
                      + worldUp  * positionOffset.y
                      + worldFwd * positionOffset.z;
        }

        transform.position = worldPos;

        if (lookAlongTangent && worldFwd.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(worldFwd, worldUp);
            transform.rotation   = Quaternion.Slerp(transform.rotation, targetRot,
                                                     rollSmoothing * Time.deltaTime);
        }
    }

    /// <summary>Teleport the camera to a specific normalised position on the spline (0–1).</summary>
    public void SetT(float normalised) => _t = Mathf.Clamp01(normalised);
}
