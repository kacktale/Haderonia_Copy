using Unity.VisualScripting;
using UnityEngine;

public class DropAttack : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 floatDir;
    private WarningSign warningSign;
    private bool attackPhaze;
    private bool drop;
    private float stayTime = 1.2f;
    private float currentTime;
    private Animator animator;
    private bool AnimDupe = false;
    private PlayerMain player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (attackPhaze)
        {
            transform.position = Vector3.MoveTowards(transform.position, floatDir, Time.deltaTime * 5);
            if (Mathf.Abs(transform.position.y - floatDir.y) <= 0.2f)
            {
                floatDir = new Vector3(PlayerMain.Instance.transform.position.x, floatDir.y, PlayerMain.Instance.transform.position.z);
                if(warningSign == null)
                {
                    warningSign = ObjectPool.instance.FindObj(PoolEnum.CircleWarningObj).GetComponent<WarningSign>();
                    warningSign.startWarning = false;
                }
                else
                {
                    warningSign.startWarning = false;
                    warningSign.gameObject.SetActive(true);
                    warningSign.transform.position = new Vector3(transform.position.x, -0.48f, transform.position.z);
                    warningSign.transform.rotation = Quaternion.Euler(90, 0, 0);
                    warningSign.transform.localScale = new Vector3(5,5,1);
                }


                Vector3 PlayerDistance = player.transform.position + Vector3.up * 4;
                if (Vector3.Distance(transform.position, PlayerDistance) <= 0.2f)
                {
                    warningSign.warningTime = stayTime;
                    warningSign.startWarning = true;
                    attackPhaze = false;
                    drop = true;
                    floatDir = new Vector3(transform.position.x, transform.position.y - 4, transform.position.z);
                }
            }
        }

        if (drop)
        {
            currentTime += Time.deltaTime;
            if(currentTime >= stayTime)
            {
                transform.position = Vector3.MoveTowards(transform.position, floatDir, Time.deltaTime * 20);
                if (Vector3.Distance(transform.position, floatDir) < 0.1f)
                {
                    AnimDupe = false;
                    if (!AnimDupe)
                    {
                        AnimDupe = true;
                        animator.SetTrigger("Idle");
                        if(Vector3.Distance(transform.position, player.transform.position) <= 2f) player.GetPlayerComponent<PlayerStat>().TakeDamage(120);
                        drop = false;
                    }
                }
                else
                {
                    if (!AnimDupe)
                    {
                        AnimDupe = true;
                        animator.SetTrigger("IsDown");
                    }
                }
            }
        }
    }

    public void StartAttack(Animator anim,PlayerMain playerInstance)
    {
        player = playerInstance;
        animator = anim;
        attackPhaze = true;
        drop = false;
        AnimDupe = false;
        currentTime = 0;
        animator.SetTrigger("IsUp");
        floatDir = new Vector3(transform.position.x, transform.position.y + 4, transform.position.z);
    }

    public void StopAttackCycle()
    {
        attackPhaze = false;
        drop = false;
        AnimDupe = false;
        currentTime = 0;
        if (warningSign != null)
        {
            warningSign.gameObject.SetActive(false);
            warningSign = null;
        }
    }
}
