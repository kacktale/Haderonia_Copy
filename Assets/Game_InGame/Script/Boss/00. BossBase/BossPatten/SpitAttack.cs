using UnityEngine;

public class SpitAttack : MonoBehaviour
{
    private Transform playerPos;

    [Header("Landing Warning (Circle)")]
    [SerializeField] private PoolEnum warningPoolType = PoolEnum.CircleWarningObj;
    [SerializeField] private float warningY = -0.48f;
    [SerializeField] private float warningDuration = 0.5f;
    [SerializeField] private float warningTimeOffset = 0.05f;

    private const float Gravity = 9.8f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerPos = PlayerMain.Instance.transform;
    }

    public void StartSpit(int amount, float spreadAngle = 60)
    {
        int i = 0;

        Vector3 diff = playerPos.position - transform.position;
        float distanceToPlayer = new Vector3(diff.x, 0, diff.z).magnitude;
        Vector3 directionToPlayer = diff.normalized;

        float targetYRotation = Mathf.Atan2(directionToPlayer.x, directionToPlayer.z) * Mathf.Rad2Deg;

        while (i++ < amount)
        {
            float relativeAngle = Random.Range(-spreadAngle * 0.5f, spreadAngle * 0.5f);
            float finalAngle = targetYRotation + relativeAngle;
            float rad = finalAngle * Mathf.Deg2Rad;

            float verticalLaunchAngle = Random.Range(30f, 60f);
            float vRad = verticalLaunchAngle * Mathf.Deg2Rad;

            float targetDistance = distanceToPlayer * Random.Range(0.8f, 1.2f);

            float requiredForce = Mathf.Sqrt((targetDistance * Gravity) / Mathf.Sin(2 * vRad));

            float xDir = Mathf.Sin(rad);
            float zDir = Mathf.Cos(rad);

            ForceBall spit = ObjectPool.instance.FindObj(PoolEnum.Spit).GetComponent<ForceBall>();

            spit.force = requiredForce;
            spit.angle = verticalLaunchAngle;
            spit.xRatio = xDir;
            spit.zRatio = zDir;

            Vector3 startPos = transform.position;
            spit.gameObject.transform.position = startPos;

            Vector3 landingPos = new Vector3(
                startPos.x + xDir * targetDistance,
                warningY,
                startPos.z + zDir * targetDistance
            );

            float vStartSpeed = requiredForce * Mathf.Sin(vRad);

            float timeToLand = (2f * vStartSpeed) / Gravity;
            float delay = timeToLand - warningDuration - warningTimeOffset;
            if (delay < 0f) delay = 0f;

            GameObject warningGO = ObjectPool.instance.FindObj(warningPoolType);
            WarningSign warningSign = warningGO.GetComponent<WarningSign>();
            warningSign.startWarning = false;
            warningSign.warningTime = Mathf.Max(0.01f, warningDuration);
            warningGO.SetActive(true);
            warningGO.transform.position = landingPos;
            warningGO.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            warningGO.transform.localScale = new Vector3(1,1,1);

            if (warningSign.warningObj != null)
                warningSign.warningObj.localScale = Vector3.zero;

            StartCoroutine(ActivateWarningAfter(warningSign, delay));

            spit.OnStart();
        }
    }

    private System.Collections.IEnumerator ActivateWarningAfter(WarningSign warningSign, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (warningSign == null) yield break;
        if (!warningSign.gameObject.activeInHierarchy) yield break;
        warningSign.startWarning = true;
    }
}
