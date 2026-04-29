using UnityEngine;

public class WarningSign : MonoBehaviour
{
    public Transform warningObj;
    public float warningTime;
    public bool startWarning = true;
    private float currentTime;
    // Update is called once per frame
    void Update()
    {
        if(startWarning) currentTime += Time.deltaTime;
        float curScale = Mathf.Min(currentTime / warningTime,1);
        warningObj.transform.localScale = new Vector3(curScale, curScale,0);
        if(currentTime >= warningTime) gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        currentTime = 0;
        warningTime = float.MaxValue;
    }
}
