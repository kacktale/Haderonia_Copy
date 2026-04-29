using UnityEngine;

public class StraitHeal : MonoBehaviour
{
    public Vector3[] spawnPos = new Vector3[4];
    public int spawnCount = 0;
    public Animator animator;

    private BossBase bossBase;

    private void Awake()
    {
        bossBase = GetComponent<BossBase>();
    }

    public void SummonHealMob(Animator aim)
    {
        animator = aim;
        aim.SetTrigger("HealReady");
        spawnCount = 0;
        if (bossBase != null)
            bossBase.invincible = true;
        for (int i = 0; i < 4; i++)
        {
            HealMob mob = ObjectPool.instance.FindObj(PoolEnum.HealMob).GetComponent<HealMob>();
            Vector3 pos = transform.position + spawnPos[i];
            mob.transform.position = pos;
            mob.upPos = new Vector3(mob.transform.position.x, 0, mob.transform.position.z);
            mob.targetPos = transform.position;
            mob.gameManager = GameManager.Instance;
            Animator animator = mob.GetComponentInChildren<Animator>();
            HealMob detailSc = mob.GetComponentInChildren<HealMob>();
            detailSc.healTarget = this;
            if (i == 0) animator.SetBool("WalkSide", true);
            else if (i == 1)
            {
                animator.SetBool("WalkSide", true);
                mob.transform.localScale = new Vector3(-0.5f, 0.5f, 0.5f);
            }
            else if (i == 3) animator.SetBool("WalkBack", true);
            spawnCount++;
        }
    }

    /// <param name="mob">비활성화할 힐 몹 오브젝트</param>
    /// <param name="grantBossHeal">보스에게 도달해 힐을 줄 때만 true (플레이어가 처치한 경우 false)</param>
    public void DestroyHealMob(GameObject mob, bool grantBossHeal = true)
    {
        spawnCount--;
        if (spawnCount <= 0)
        {
            if (animator != null)
                animator.SetTrigger("Idle");
            if (bossBase != null)
                bossBase.invincible = false;
        }
        if (grantBossHeal && bossBase != null)
            bossBase.OnHeal(50);
        if (mob != null)
            mob.SetActive(false);
    }

    public void ResetSummonState()
    {
        spawnCount = 0;
        if (bossBase != null)
            bossBase.invincible = false;
        if (animator != null)
        {
            animator.SetTrigger("Idle");
        }
    }
}
