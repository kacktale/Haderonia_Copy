using UnityEngine;
using static DamageCalculator;
using EnumTypes;
using UnityEngine.Events;
using UnityEngine.Playables;
using PlayState = UnityEngine.Playables.PlayState;
using UnityEngine.Timeline;

public class BossBase : Entity, IDamageAble
{
    [SerializeField] protected BossState bossState = BossState.idle;

    [SerializeField] protected BossUISystem bossUISystem;

    [SerializeField] protected int bossPhase;
    public int currentPhase = 0;

    [SerializeField] protected UnityEvent deathEvent;

    [Inject] public GameManager gameManager;
    private DamagePopupManager damagePopupManager;
    public PlayerMain playerInstance;
    public PlayableDirector playableDirector;
    public TimelineAsset[] PhaseTimeline;

    private Vector3 standPos;

    private void Awake()
    {
        standPos = transform.position;
        curHp = maxHp;
        bossUISystem.SetHP(maxHp, maxHp);
        damagePopupManager = gameManager.GetManager<DamagePopupManager>();
        playerInstance = PlayerMain.Instance;
        playableDirector.Play();
    }

    void OnValidate()
    {
        if(bossPhase < 0) bossPhase = 0;

        if(PhaseTimeline == null || PhaseTimeline.Length != bossPhase && bossPhase < 10)
        {
            System.Array.Resize(ref PhaseTimeline, bossPhase + 2);
        }
    }

    private void Update() // 테스트용
    {
        // 테스트용: U 키 누르면 100 데미지
        if (Input.GetKeyDown(KeyCode.U))
        {
            OnDamage(100, DamageType.Physical);
        }
        if (Input.GetKeyDown(KeyCode.I))
        {
            OnDamage(100, DamageType.Magic);
        }
        if (Input.GetKeyDown(KeyCode.O))
        {
            OnDamage(100, DamageType.Normal);
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            OnDamage(100, DamageType.Fixed);
        }
    }


    public virtual void OnDamage(int baseDamage, DamageType damageType = DamageType.Normal, float criticalChance = 0)
    {
        if (bossState == BossState.downTime || bossState == BossState.die || invincible)
            return;

        bool isCritical = DamageCalculator.RollCritical(criticalChance);

        int finalDamage = DamageCalculator.CalculateDamage(
            baseDamage,
            damageType,
            defaltDefence,
            physicalDefence,
            magicDefence,
            isCritical
        );

        curHp -= finalDamage;
        if (curHp <= 0)
        {
            if (currentPhase < bossPhase)
            {
                currentPhase++;
                playableDirector.playableAsset = PhaseTimeline[currentPhase];
                playableDirector.Play();
                curHp = 1000;
            }
            else OnDie();
        }

        damagePopupManager.SpawnPopup(finalDamage, this.gameObject, damageType, isCritical);

        bossUISystem.UpdateHP(curHp, maxHp, finalDamage);
    }

    public virtual void OnDie()
    {
        curHp = 0;
        bossState = BossState.die;
        playableDirector.playableAsset = PhaseTimeline[PhaseTimeline.Length - 1];
        playableDirector.Play();
    }

    public virtual void OnReset()
    {
        curHp = maxHp;
        currentPhase = 0;
        gameObject.SetActive(true);
        transform.position = standPos;
        playableDirector.playableAsset = PhaseTimeline[0];
        playableDirector.Play();
        bossUISystem.UpdateHP(curHp, maxHp, 0);
    }

    /// <summary>플레이어 사망(게임 실패) 시 패턴·타임라인을 멈출 때 호출합니다.</summary>
    public virtual void OnGameFail()
    {
        invincible = true;
        if (playableDirector != null && playableDirector.state == PlayState.Playing)
            playableDirector.Pause();
    }

    public void OnHeal(int baseHeal)
    {
        curHp = Mathf.Min(curHp + baseHeal, maxHp);
        damagePopupManager.SpawnPopup(baseHeal, this.gameObject, DamageType.Heal);
    }
}
