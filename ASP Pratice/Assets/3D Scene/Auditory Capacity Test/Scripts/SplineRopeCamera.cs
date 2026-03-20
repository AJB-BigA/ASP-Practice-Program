using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

// Attach to the Camera (child of player).
// The camera's world position is locked to the nearest point on the spline
// to the player, like a bead on a wire being pulled along by the player below.
public class SplineRopeCamera : MonoBehaviour
{
    [Header("Spline")]
    [SerializeField] SplineContainer splineContainer;

    [Header("Offset")]
    [SerializeField] Vector3 positionOffset = Vector3.zero;
    [SerializeField] bool lookAlongTangent = true;
    [SerializeField] float rollSmoothing = 5f;

    void LateUpdate()
    {
        if (splineContainer == null) return;

        var spline = splineContainer.Spline;

        // Sample the player's world position (this camera's parent)
        Vector3 playerWorldPos = transform.parent != null
            ? transform.parent.position
            : transform.position;

        // Query nearest spline point in spline-local space
        Vector3 localPlayerPos = splineContainer.transform.InverseTransformPoint(playerWorldPos);
        SplineUtility.GetNearestPoint(spline, (float3)localPlayerPos, out _, out float t);

        // Evaluate position, tangent, and up at that t
        SplineUtility.Evaluate(spline, t, out float3 splinePos, out float3 tangent, out float3 up);

        Vector3 worldPos = splineContainer.transform.TransformPoint((Vector3)splinePos);
        Vector3 worldFwd = splineContainer.transform.TransformDirection((Vector3)tangent).normalized;
        Vector3 worldUp  = splineContainer.transform.TransformDirection((Vector3)up).normalized;

        // Apply offset in spline-local frame
        if (positionOffset != Vector3.zero)
        {
            Vector3 right = Vector3.Cross(worldFwd, worldUp);
            worldPos += right    * positionOffset.x
                      + worldUp  * positionOffset.y
                      + worldFwd * positionOffset.z;
        }

        // Override world position (works even as a child of the player)
        transform.position = worldPos;

        if (lookAlongTangent && worldFwd.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(worldFwd, worldUp);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot,
                                                   rollSmoothing * Time.deltaTime);
        }
    }
}
