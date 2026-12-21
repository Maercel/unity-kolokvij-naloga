using UnityEngine;
using UnityEngine.InputSystem;

public class TurretController : MonoBehaviour
{
    public Transform barrel;

    public float yawSpeed = 90f;
    public float pitchSpeed = 45f;
    public float minPitch = -5f;
    public float maxPitch = 35f;

    float pitch;
    float worldYaw;
    Space lastSpace = Space.Self;

    void Start()
    {
        if (DemoManager.Instance != null)
            DemoManager.Instance.ResetDone += OnReset;
    }

    void OnDestroy()
    {
        if (DemoManager.Instance != null)
            DemoManager.Instance.ResetDone -= OnReset;
    }

    void OnReset()
    {
        pitch = 0f;
        worldYaw = transform.eulerAngles.y;
        transform.localRotation = Quaternion.identity;
        barrel.localRotation = Quaternion.identity;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null)
            return;

        Space space = DemoManager.Instance != null ? DemoManager.Instance.CurrentSpace : Space.Self;
        float dt = Time.deltaTime;

        if (space != lastSpace)
            OnSpaceChanged(space);

        float yawInput = (kb.rightArrowKey.isPressed ? 1f : 0f) - (kb.leftArrowKey.isPressed ? 1f : 0f);
        float pitchInput = (kb.upArrowKey.isPressed ? 1f : 0f) - (kb.downArrowKey.isPressed ? 1f : 0f);
        pitch = Mathf.Clamp(pitch + pitchInput * pitchSpeed * dt, minPitch, maxPitch);

        if (space == Space.Self)
        {
            transform.Rotate(0f, yawInput * yawSpeed * dt, 0f, Space.Self);
            barrel.localRotation = Quaternion.Euler(-pitch, 0f, 0f);
        }
        else
        {
            worldYaw += yawInput * yawSpeed * dt;
            transform.rotation = Quaternion.Euler(0f, worldYaw, 0f);
            barrel.rotation = Quaternion.Euler(-pitch, worldYaw, 0f);
        }
    }

    void OnSpaceChanged(Space space)
    {
        if (space == Space.World)
        {
            worldYaw = transform.eulerAngles.y;
        }
        else
        {
            transform.localRotation = Quaternion.Euler(0f, transform.localEulerAngles.y, 0f);
        }
        lastSpace = space;
    }
}
