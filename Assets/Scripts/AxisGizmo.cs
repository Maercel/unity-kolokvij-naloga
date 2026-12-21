using UnityEngine;

public class AxisGizmo : MonoBehaviour
{
    public float length = 2f;
    public float width = 0.06f;
    public Material lineMaterial;

    LineRenderer localX, localY, localZ;
    LineRenderer worldX, worldY, worldZ;

    void Awake()
    {
        if (lineMaterial == null)
            lineMaterial = new Material(Shader.Find("Sprites/Default"));

        localX = CreateLine("LocalX", Color.red, width);
        localY = CreateLine("LocalY", Color.green, width);
        localZ = CreateLine("LocalZ", Color.blue, width);

        float w = width * 0.5f;
        worldX = CreateLine("WorldX", new Color(1f, 0.6f, 0.6f, 0.6f), w);
        worldY = CreateLine("WorldY", new Color(0.6f, 1f, 0.6f, 0.6f), w);
        worldZ = CreateLine("WorldZ", new Color(0.6f, 0.6f, 1f, 0.6f), w);
    }

    LineRenderer CreateLine(string lineName, Color color, float lineWidth)
    {
        var go = new GameObject(lineName);
        go.transform.SetParent(transform, false);
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.sharedMaterial = lineMaterial;
        lr.startColor = lr.endColor = color;
        lr.startWidth = lr.endWidth = lineWidth;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows = false;
        return lr;
    }

    void LateUpdate()
    {
        Vector3 origin = transform.position;
        
        SetLine(localX, origin, transform.right);
        SetLine(localY, origin, transform.up);
        SetLine(localZ, origin, transform.forward);

        bool selected = DemoManager.Instance != null && DemoManager.Instance.Selected == transform;
        worldX.enabled = worldY.enabled = worldZ.enabled = selected;
        if (selected)
        {
            SetLine(worldX, origin, Vector3.right);
            SetLine(worldY, origin, Vector3.up);
            SetLine(worldZ, origin, Vector3.forward);
        }
    }

    void SetLine(LineRenderer lr, Vector3 origin, Vector3 direction)
    {
        lr.SetPosition(0, origin);
        lr.SetPosition(1, origin + direction * length);
    }
}
