using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -10f);
    
    public bool LocalOffset { get; private set; } = false;

    void LateUpdate()
    {
        if (target == null)
            return;

        var kb = Keyboard.current;
        if (kb != null && kb.cKey.wasPressedThisFrame)
            LocalOffset = !LocalOffset;
        
        transform.position = LocalOffset
            ? target.position + target.rotation * offset
            : target.position + offset;
        transform.LookAt(target.position + Vector3.up);
    }
}
