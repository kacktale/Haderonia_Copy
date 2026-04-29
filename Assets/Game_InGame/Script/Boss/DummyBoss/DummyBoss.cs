using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(BossUISystem))]
[RequireComponent(typeof(StraitAttack))]
[RequireComponent(typeof(MakeCylinder))]
[RequireComponent(typeof(DropAttack))]
[RequireComponent(typeof(StraitHeal))]
[RequireComponent(typeof(SpitAttack))]
[RequireComponent(typeof(RushAttack))]
public class DummyBoss : BossBase
{
    public StraitAttack straitPattern;
    public MakeCylinder cylinderPattern;
    public DropAttack dropAttackPattern;
    public StraitHeal straitHealPattern;
    public SpitAttack spitAttackPattern;
    public RushAttack rushAttackPattern;
    public Animator animator;
    public Vector3 midPos;

    [SerializeField] private string baseLayerIdleStateName = "Trash_Idle";

    private int beforeAct = int.MaxValue;
    [SerializeField] private bool healact = false;
    private bool startTurn = false;
    private Coroutine attackPatternCoroutine;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        invincible = true;
        playableDirector.stopped += OnTimelineStopped;
        GameFailCanvas.instance.boss = this;
    }

    IEnumerator AttackPattern()
    {
        while (startTurn)
        {
            int maxTurnValue = 3;
            if (curHp <= maxHp / 2 && !healact)
            {
                yield return new WaitForSeconds(0.5f);
                straitHealPattern.SummonHealMob(animator);
                yield return new WaitForSeconds(12);
                healact = true;
            }
            else
            {
                for(int i = 0; i < 2; i++)
                {
                    spitAttackPattern.StartSpit(5);
                    animator.SetTrigger("Spit");
                    yield return new WaitForSeconds(1.2f);
                }
                int randomAttack = Random.Range(0, maxTurnValue);
                if (beforeAct == randomAttack) randomAttack = (randomAttack + 1) % 3;
                beforeAct = randomAttack;
                switch (randomAttack)
                {
                    case 0:
                        straitPattern.MakeWarningSign(0);
                        yield return new WaitForSeconds(straitPattern.startAttackTime + straitPattern.stopAttackTime + 0.5f);
                        straitPattern.MakeWarningSign(45);
                        yield return new WaitForSeconds(straitPattern.startAttackTime + straitPattern.stopAttackTime + 0.5f);
                        break;
                    case 1:
                        dropAttackPattern.StartAttack(animator, playerInstance);
                        yield return new WaitForSeconds(8);
                        break;
                    case 2:
                        for (int i = 0; i < 4; i++)
                        {
                            if (!startTurn) break;
                            while (!rushAttackPattern.moveAble && rushAttackPattern.startTimer) yield return new WaitForSeconds(0.5f);
                            animator.SetTrigger("Roll");
                            rushAttackPattern.SetTarget(playerInstance);
                            yield return new WaitForSeconds(rushAttackPattern.aimTimerLimit + 0.5f);
                            animator.SetTrigger("Idle");
                            yield return new WaitForSeconds(0.5f);
                        }
                        break;
                }
                if (Vector3.Distance(transform.position, midPos) > 0.3f)
                {
                    transform.position = midPos;
                }
                yield return new WaitForSeconds(2f);
            }
        }
    }

    void SnapAnimatorToIdle()
    {
        if (animator == null) return;
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Trigger)
                animator.ResetTrigger(p.name);
        }
        if (!string.IsNullOrEmpty(baseLayerIdleStateName))
        {
            animator.Play(baseLayerIdleStateName, 0, 0f);
            animator.Update(0f);
        }
    }

    void OnTimelineStopped(PlayableDirector aDirector)
    {
        if (playableDirector == aDirector)
        {
            if (!startTurn)
            {
                invincible = false;
                startTurn = true;
                attackPatternCoroutine = StartCoroutine(AttackPattern());
            }
            else
            {
                startTurn = false;
                if (attackPatternCoroutine != null)
                {
                    StopCoroutine(attackPatternCoroutine);
                    attackPatternCoroutine = null;
                }
                gameObject.SetActive(false);
            }
        }
    }

    public override void OnReset()
    {
        base.OnReset();
        startTurn = false;
        if (attackPatternCoroutine != null)
        {
            StopCoroutine(attackPatternCoroutine);
            attackPatternCoroutine = null;
        }
        beforeAct = int.MaxValue;
        healact = false;
        DisablePattern();
    }

    public override void OnGameFail()
    {
        startTurn = false;
        if (attackPatternCoroutine != null)
        {
            StopCoroutine(attackPatternCoroutine);
            attackPatternCoroutine = null;
        }
        DisablePattern();
        base.OnGameFail();
    }

    void ClearPooledBattleEffects()
    {
        if (ObjectPool.instance == null) return;
        ObjectPool.instance.DeactivateAll(PoolEnum.Spit);
        ObjectPool.instance.DeactivateAll(PoolEnum.Tenticle);
        ObjectPool.instance.DeactivateAll(PoolEnum.Bullet);
        ObjectPool.instance.DeactivateAll(PoolEnum.BulletRoot);
        ObjectPool.instance.DeactivateAll(PoolEnum.Slow);
        ObjectPool.instance.DeactivateAll(PoolEnum.WarningObj);
        ObjectPool.instance.DeactivateAll(PoolEnum.CircleWarningObj);
        ObjectPool.instance.DeactivateAll(PoolEnum.HealMob);
    }

    public override void OnDie()
    {
        DisablePattern();
        base.OnDie();
    }

    void DisablePattern()
    {
        rushAttackPattern.ResetTurn();
        straitHealPattern.ResetSummonState();
        straitPattern.StopAttackCycle();
        dropAttackPattern.StopAttackCycle();
        transform.position = midPos;
        ClearPooledBattleEffects();
        SnapAnimatorToIdle();
    }

    void OnDisable()
    {
        playableDirector.stopped -= OnTimelineStopped;
    }
}
