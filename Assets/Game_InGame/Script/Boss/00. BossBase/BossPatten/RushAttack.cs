using UnityEngine;

public class RushAttack : MonoBehaviour
{
    private Rigidbody rb;
    public float dashForce = 30f;
    public float extraDistance = 2f;
    public int damage = 10;

    private Vector3 finalTargetPos;
    private Vector3 dashDirection;
    public bool moveAble = false;

    [SerializeField] private PlayerMain player;
    private PlayerStat PlayerStat;
    private WarningSign warningSign;

    public bool startTimer = false;
    public float aimTimerLimit = 3f;
    private float currentTimer;

    void Awake() => rb = GetComponent<Rigidbody>();

    public void SetTarget(PlayerMain target, int damageValue = 10, float setAimTimer = 2f)
    {
        if (target == null) return;
        player = target;
        damage = damageValue;
        aimTimerLimit = setAimTimer;

        warningSign = ObjectPool.instance.FindObj(PoolEnum.WarningObj).GetComponent<WarningSign>();
        warningSign.startWarning = false;

        warningSign.transform.position = new Vector3(transform.position.x, 0, transform.position.z);

        warningSign.transform.localPosition = new Vector3(warningSign.transform.localPosition.x, 1.57f, warningSign.transform.localPosition.z);

        UpdateTargetPos();
        startTimer = true;
    }

    void UpdateTargetPos()
    {
        if (player == null) return;
        if (!PlayerStat) PlayerStat = player.GetPlayerComponent<PlayerStat>();

        Vector3 dir = player.gameObject.transform.position - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude < 0.0001f)
        {
            Vector3 f = transform.forward;
            f.y = 0f;
            dashDirection = f.sqrMagnitude > 0.0001f ? f.normalized : Vector3.forward;
        }
        else
            dashDirection = dir.normalized;

        finalTargetPos = player.gameObject.transform.position + (dashDirection * extraDistance);
        finalTargetPos.y = transform.position.y;

        float targetDistance = Vector3.Distance(finalTargetPos, transform.position);

        Quaternion lookRotation = Quaternion.LookRotation(dashDirection);
        warningSign.transform.rotation = lookRotation * Quaternion.Euler(90, 0, 0);
        warningSign.transform.localScale = new Vector3(2, targetDistance, 1);
    }

    void FixedUpdate()
    {
        if (startTimer)
        {
            currentTimer += Time.fixedDeltaTime;
            if (currentTimer >= aimTimerLimit)
            {
                warningSign.warningTime = 0.5f;
                warningSign.startWarning = true;
            }
            else UpdateTargetPos();

            if (currentTimer >= aimTimerLimit + 0.5f)
            {
                StartDash();
                startTimer = false;
                currentTimer = 0;
            }
        }

        if (moveAble)
        {
            rb.linearVelocity = dashDirection * dashForce;
            CheckDashStatus();
        }
    }

    private void CheckDashStatus()
    {
        if (player == null) return;
        Vector3 toTarget = finalTargetPos - transform.position;

        float dot = Vector3.Dot(dashDirection, toTarget);

        float distToTarget = toTarget.magnitude;
        float distToPlayer = Vector3.Distance(transform.position, player.gameObject.transform.position);

        if (distToTarget <= 0.5f || dot < 0)
        {
            StopDash();
            return;
        }

        if (distToPlayer <= 0.7f)
        {
            PlayerStat.TakeDamage(damage);
            Debug.Log("Rush Player Hit!");
        }
    }

    public void StartDash() => moveAble = true;

    private void StopDash()
    {
        moveAble = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        Debug.Log("Dash Stopped Safely");
    }

    public void ResetTurn()
    {
        if(warningSign) warningSign.gameObject.SetActive(false);
        startTimer = false;
        moveAble = false;
        currentTimer = 0;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}