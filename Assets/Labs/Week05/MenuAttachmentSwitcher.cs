using UnityEngine;

// Week 5 Task 3 helper: switch the menu between world-, hand- and head-locked
// without rebuilding the scene. Keys 1/2/3 in Play Mode, or set Mode in the Inspector.
public class MenuAttachmentSwitcher : MonoBehaviour
{
    public enum Mode { WorldLocked, HandLocked, HeadLocked }
    public Mode mode = Mode.WorldLocked;
    public Transform handAnchor;      // a controller transform under XR Origin
    public HeadLockedMenu headLocked; // disabled unless Mode = HeadLocked
    public Vector3 handLocalPosition = new Vector3(0f, 0.08f, 0.12f);
    public Vector3 handLocalEuler = new Vector3(45f, 0f, 0f);

    private Vector3 worldPos;
    private Quaternion worldRot;
    private Mode applied = (Mode)(-1);

    void Awake()
    {
        worldPos = transform.position;
        worldRot = transform.rotation;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) mode = Mode.WorldLocked;
        if (Input.GetKeyDown(KeyCode.Alpha2)) mode = Mode.HandLocked;
        if (Input.GetKeyDown(KeyCode.Alpha3)) mode = Mode.HeadLocked;
        if (mode != applied) Apply();
    }

    public void Apply()
    {
        applied = mode;
        if (headLocked != null) headLocked.enabled = mode == Mode.HeadLocked;
        switch (mode)
        {
            case Mode.WorldLocked:
                transform.SetParent(null, false);
                transform.SetPositionAndRotation(worldPos, worldRot);
                break;
            case Mode.HandLocked:
                if (handAnchor == null) return;
                transform.SetParent(handAnchor, false);
                transform.localPosition = handLocalPosition;
                transform.localRotation = Quaternion.Euler(handLocalEuler);
                break;
            case Mode.HeadLocked:
                transform.SetParent(null, true);
                break;
        }
        Debug.Log("Menu attachment mode: " + mode);
    }
}
