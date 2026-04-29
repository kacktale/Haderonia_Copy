using EnumTypes;
using UnityEngine;

public class HealMob : Entity, IDamageAble
{
    public Vector3 upPos;
    public Vector3 targetPos;

    private bool upAnimation = true;

    [Inject] public GameManager gameManager;
    private DamagePopupManager damagePopupManager;
    public StraitHeal healTarget;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        damagePopupManager = gameManager.GetManager<DamagePopupManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (upAnimation)
        {
            transform.position = Vector3.Lerp(transform.position, upPos, Time.deltaTime / 0.2f);
            if(Vector3.Distance(transform.position,upPos) <= 0.2f) upAnimation = false;
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position,targetPos,Time.deltaTime / 2.5f);
            if (Vector3.Distance(transform.position, targetPos) <= 2.2f)
            {
                upAnimation = true;
                healTarget?.DestroyHealMob(gameObject, true);
            }
        }
    }

    public void OnDamage(int baseDamage, DamageType damageType = DamageType.Normal, float criticalChance = 0)
    {
        if (!this.gameObject.activeInHierarchy)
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
            curHp = 0;
            if (healTarget != null)
                healTarget.DestroyHealMob(gameObject, false);
            else
                gameObject.SetActive(false);
        }

        damagePopupManager.SpawnPopup(finalDamage, this.gameObject, damageType, isCritical);
    }
}
