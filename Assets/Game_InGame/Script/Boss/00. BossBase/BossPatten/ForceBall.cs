using UnityEngine;

public class ForceBall : MonoBehaviour
{
    public float force;
    public float angle;

    public float xRatio = 1f;
    public float zRatio = 1f;

    private float gravity = 9.8f;
    private float vStartSpeed;
    private float hTotalSpeed;

    private Vector3 horizontalVelocity;
    [SerializeField] private float currentVForce;
    private float currentTime;
    private bool canStart = false;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if(!canStart) return;
        if (currentVForce >= -vStartSpeed)
        {
            currentTime += Time.deltaTime;
            currentVForce = vStartSpeed - (gravity * currentTime);

            Vector3 moveStep = (horizontalVelocity + Vector3.up * currentVForce) * Time.deltaTime;
            transform.position += moveStep;
        }
        else
        {
            canStart = false;
            GameObject slowPad = ObjectPool.instance.FindObj(PoolEnum.Slow);
            slowPad.transform.position = new Vector3(transform.position.x, -0.47f, transform.position.z);
            slowPad.transform.rotation = Quaternion.Euler(90, 0, 0);
            animator.SetTrigger("Pop");
        }
    }

    public void OnStart()
    {
        float rad = angle * Mathf.Deg2Rad;

        vStartSpeed = force * Mathf.Sin(rad);
        hTotalSpeed = force * Mathf.Cos(rad);

        Vector3 direction = new Vector3(xRatio, 0, zRatio).normalized;

        horizontalVelocity = direction * hTotalSpeed;

        currentVForce = vStartSpeed;
        currentTime = 0;
        canStart = true;
    }

    public void OnPoped()
    {
        gameObject.SetActive(false);
    }
}