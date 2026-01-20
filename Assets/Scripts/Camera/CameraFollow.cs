using UnityEngine;

public class CameraFollowCharacter : MonoBehaviour
{
    [Header("Follow Settings")]
    [Tooltip("How fast the camera moves to target")]
    [Range(1f, 10f)]
    public float followSpeed = 5f;

    [Header("Camera Position")]
    [Tooltip("Offset from character position")]
    public Vector3 offset = new Vector3(0f, 2f, -5f);

    [Header("Rotation")]
    [Tooltip("Should camera look at character?")]
    public bool lookAtTarget = true;

    [Tooltip("Height offset for look-at point")]
    public float lookAtHeightOffset = 1f;

    private Transform currentTarget;
    private Vector3 velocity = Vector3.zero;

    /// <summary>
    /// Sets the camera to follow a new target character
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        if (newTarget == null)
        {
            Debug.LogWarning("CameraFollow: Attempted to set null target");
            return;
        }

        currentTarget = newTarget;
        Debug.Log($"Camera now following: {newTarget.name}");
    }

    /// <summary>
    /// Instantly snaps camera to target (no smooth movement)
    /// Useful for initial setup
    /// </summary>
    public void SnapToTarget(Transform target)
    {
        if (target == null) return;

        currentTarget = target;
        transform.position = target.position + offset;

        if (lookAtTarget)
        {
            Vector3 lookPoint = target.position + Vector3.up * lookAtHeightOffset;
            transform.LookAt(lookPoint);
        }
    }

    void LateUpdate()
    {
        if (currentTarget == null) return;

        // Calculate desired position
        Vector3 targetPosition = currentTarget.position + offset;

        // Smooth movement using SmoothDamp
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            1f / followSpeed
        );

        // Optional: Look at character
        if (lookAtTarget)
        {
            Vector3 lookPoint = currentTarget.position + Vector3.up * lookAtHeightOffset;
            transform.LookAt(lookPoint);
        }
    }

    /// <summary>
    /// Alternative smooth follow using Lerp
    /// Call this if you want more linear movement
    /// </summary>
    public void LerpFollow()
    {
        if (currentTarget == null) return;

        Vector3 targetPosition = currentTarget.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

        if (lookAtTarget)
        {
            Vector3 lookPoint = currentTarget.position + Vector3.up * lookAtHeightOffset;
            transform.LookAt(lookPoint);
        }
    }
}