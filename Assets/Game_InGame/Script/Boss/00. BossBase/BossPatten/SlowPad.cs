using UnityEngine;

public class SlowPad : MonoBehaviour
{
    public float disappearTime = 4;
    private float currentTime;
    void Update()
    {
        currentTime += Time.deltaTime;
        if(currentTime >= disappearTime) gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        currentTime = 0;
    }
}
