using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DemoManager : MonoBehaviour
{
    public static DemoManager Instance { get; private set; }

    [Tooltip("Parts selectable with keys 1, 2, 3 (tank, turret, barrel).")]
    public Transform[] parts;
    public string[] partNames = { "Tank", "Turret", "Barrel" };

    [Tooltip("Local scale factor (localScale *= factor).")]
    public float localScaleFactor = 1.1f;
    [Tooltip("World scale step (target lossyScale).")]
    public float worldScaleStep = 1.0f;

    public Space CurrentSpace { get; private set; } = Space.Self;
    public int SelectedIndex { get; private set; }

    public Transform Selected =>
        parts != null && parts.Length > 0 ? parts[SelectedIndex] : null;

    public string SelectedName =>
        partNames != null && SelectedIndex < partNames.Length ? partNames[SelectedIndex] : Selected?.name;
    
    public event Action ResetDone;

    static readonly Key[] SelectKeys = { Key.Digit1, Key.Digit2, Key.Digit3 };
    static readonly Key[] SelectNumpadKeys = { Key.Numpad1, Key.Numpad2, Key.Numpad3 };

    Vector3[] startPositions;
    Quaternion[] startRotations;
    Vector3[] startScales;

    void Awake()
    {
        Instance = this;

        startPositions = new Vector3[parts.Length];
        startRotations = new Quaternion[parts.Length];
        startScales = new Vector3[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            startPositions[i] = parts[i].localPosition;
            startRotations[i] = parts[i].localRotation;
            startScales[i] = parts[i].localScale;
        }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null)
            return;

        if (kb.tabKey.wasPressedThisFrame)
            CurrentSpace = CurrentSpace == Space.Self ? Space.World : Space.Self;

        for (int i = 0; i < parts.Length && i < SelectKeys.Length; i++)
        {
            if (kb[SelectKeys[i]].wasPressedThisFrame || kb[SelectNumpadKeys[i]].wasPressedThisFrame)
                SelectedIndex = i;
        }

        if (kb.pageUpKey.wasPressedThisFrame || kb.numpadPlusKey.wasPressedThisFrame)
            ChangeScale(+1);
        if (kb.pageDownKey.wasPressedThisFrame || kb.numpadMinusKey.wasPressedThisFrame)
            ChangeScale(-1);

        if (kb.rKey.wasPressedThisFrame)
            ResetAll();
    }

    void ChangeScale(int direction)
    {
        Transform t = Selected;
        if (t == null)
            return;

        if (CurrentSpace == Space.Self)
        {
            float factor = direction > 0 ? localScaleFactor : 1f / localScaleFactor;
            t.localScale *= factor;
        }
        else
        {
            float current = t.lossyScale.x;
            float target = Mathf.Round(current / worldScaleStep) * worldScaleStep + direction * worldScaleStep;
            target = Mathf.Max(worldScaleStep, target);

            Vector3 parentScale = t.parent != null ? t.parent.lossyScale : Vector3.one;
            t.localScale = new Vector3(
                target / parentScale.x,
                target / parentScale.y,
                target / parentScale.z);
        }
    }

    void ResetAll()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].localPosition = startPositions[i];
            parts[i].localRotation = startRotations[i];
            parts[i].localScale = startScales[i];
        }
        ResetDone?.Invoke();
    }
}
