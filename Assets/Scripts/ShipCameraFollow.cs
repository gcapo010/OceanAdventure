using UnityEngine;

// Smooth third-person follow camera. Attach to the Main Camera.
public class ShipCameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Framing")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -10f);
    [SerializeField] private float positionLerp = 5f;
    [SerializeField] private float rotationLerp = 4f;
    [SerializeField] private float lookAtHeight = 1.0f;

    private void LateUpdate()
    {
        if (target == null) return;

        // Desired position is behind the target, in target space.
        Vector3 desiredPos = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos,
                                          1f - Mathf.Exp(-positionLerp * Time.deltaTime));

        // Look at a point slightly above the ship.
        Vector3 lookPoint = target.position + Vector3.up * lookAtHeight;
        Quaternion desiredRot = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot,
                                              1f - Mathf.Exp(-rotationLerp * Time.deltaTime));
    }
}
