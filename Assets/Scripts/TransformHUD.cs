using UnityEngine;

public class TransformHUD : MonoBehaviour
{
    public CameraFollow cameraFollow;

    GUIStyle label;
    GUIStyle header;
    GUIStyle help;

    void InitStyles()
    {
        if (label != null)
            return;

        label = new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true };
        header = new GUIStyle(label) { fontStyle = FontStyle.Bold };
        help = new GUIStyle(label) { fontSize = 14 };
    }

    void OnGUI()
    {
        var m = DemoManager.Instance;
        if (m == null || m.Selected == null)
            return;

        InitStyles();
        Transform t = m.Selected;

        string mode = m.CurrentSpace == Space.Self
            ? "<color=#7CFC00>LOCAL (Space.Self)</color>"
            : "<color=#FFA500>WORLD (Space.World)</color>";

        GUILayout.BeginArea(new Rect(10, 10, 640, 260), GUI.skin.box);
        GUILayout.Label($"Mode: {mode}     Selected: <b>{m.SelectedName}</b>", label);
        GUILayout.Space(6);

        Row("", "Local", "World", header);
        Row("Position", V(t.localPosition), V(t.position), label);
        Row("Rotation", V(t.localEulerAngles, "F0"), V(t.eulerAngles, "F0"), label);
        Row("Scale", V(t.localScale), V(t.lossyScale), label);

        GUILayout.Space(6);
        string cam = cameraFollow != null && !cameraFollow.LocalOffset ? "world" : "local";
        GUILayout.Label($"Camera offset: {cam}", label);
        GUILayout.EndArea();

        const string controls =
            "WASD drive   ←/→ turret   ↑/↓ barrel\n" +
            "Tab local/world   1/2/3 select part   PgUp/PgDn or num +/− scale\n" +
            "C camera   R reset";
        GUI.Label(new Rect(10, Screen.height - 70, 800, 70), controls, help);
    }

    static void Row(string name, string local, string world, GUIStyle style)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(name, style, GUILayout.Width(150));
        GUILayout.Label(local, style, GUILayout.Width(220));
        GUILayout.Label(world, style);
        GUILayout.EndHorizontal();
    }

    static string V(Vector3 v, string format = "F2") =>
        $"({v.x.ToString(format)}, {v.y.ToString(format)}, {v.z.ToString(format)})";
}
