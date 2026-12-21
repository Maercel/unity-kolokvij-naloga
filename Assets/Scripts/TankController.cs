using UnityEngine;
using UnityEngine.InputSystem;

public class TankController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float turnSpeed = 90f;

    [Header("Ground")]
    [Tooltip("Layers the tank can drive on.")]
    public LayerMask groundMask = ~0;
    [Tooltip("Half size of the tank's footprint in local units (x = half width, y = half length).")]
    public Vector2 footprint = new Vector2(0.75f, 1.6f);
    [Tooltip("How far above the tank the ground rays start.")]
    public float rayHeight = 50f;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null)
            return;

        Space space = DemoManager.Instance != null ? DemoManager.Instance.CurrentSpace : Space.Self;
        float dt = Time.deltaTime;

        float move = Axis(kb.wKey.isPressed, kb.sKey.isPressed);
        float turn = Axis(kb.dKey.isPressed, kb.aKey.isPressed);

        Vector3 oldPosition = transform.position;
        Quaternion oldRotation = transform.rotation;

        transform.Translate(Vector3.forward * (move * moveSpeed * dt), space);
        transform.Rotate(Vector3.up, turn * turnSpeed * dt, space);

        if (!StayOnGround())
            transform.SetPositionAndRotation(oldPosition, oldRotation);
    }
    
    bool StayOnGround()
    {
        Vector3[] corners =
        {
            transform.TransformPoint(new Vector3(-footprint.x, 0f, -footprint.y)),
            transform.TransformPoint(new Vector3(footprint.x, 0f, -footprint.y)),
            transform.TransformPoint(new Vector3(-footprint.x, 0f, footprint.y)),
            transform.TransformPoint(new Vector3(footprint.x, 0f, footprint.y)),
        };
        foreach (Vector3 corner in corners)
        {
            if (!GroundBelow(corner, out _))
                return false;
        }

        if (!GroundBelow(transform.position, out RaycastHit centre))
            return false;

        Vector3 p = transform.position;
        p.y = centre.point.y;
        transform.position = p;
        return true;
    }

    bool GroundBelow(Vector3 point, out RaycastHit hit)
    {
        Vector3 origin = new Vector3(point.x, point.y + rayHeight, point.z);
        return Physics.Raycast(origin, Vector3.down, out hit, rayHeight * 2f, groundMask,
            QueryTriggerInteraction.Ignore);
    }

    static float Axis(bool positive, bool negative) => (positive ? 1f : 0f) - (negative ? 1f : 0f);
}
