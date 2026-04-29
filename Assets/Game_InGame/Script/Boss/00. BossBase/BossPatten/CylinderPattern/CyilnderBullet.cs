using UnityEngine;

public class CyilnderBullet : BulletRoot
{
    public Vector3 widePos;
    public Vector3 startPos;
    public Vector3 shortPos;

    public float rotationSpeed;

    private bool wideMode = false;
    private bool shortMode = false;
    public bool rotateMode = true;
    public bool imdiateMove = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 targetPos = startPos;
        if(rotateMode) transform.Rotate(0,-speed, 0);
        if (shortMode) targetPos = shortPos;
        else if (wideMode) targetPos = widePos;

        if (!imdiateMove) transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * rotationSpeed);
        else transform.position += transform.forward * Time.deltaTime * speed;
    }

    [ContextMenu("ShortMode(For Debug)")]
    public void StartGapShort()
    {
        if(shortMode) return;
        if(shortPos == Vector3.zero) shortPos = startPos / 2;
        wideMode = false;
        shortMode = true;
    }

    [ContextMenu("WideMode(For Debug)")]
    public void StartGapWide()
    {
        if (wideMode) return;
        if (widePos == Vector3.zero) widePos = startPos * 4;
        shortMode = false;
        wideMode = true;
    }

    [ContextMenu("NomalMode(For Debug)")]
    public void StartGapNomal()
    {
        if (!wideMode && !shortMode) return;
        shortMode = false;
        wideMode = false;
    }
}
