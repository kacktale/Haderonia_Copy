using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(GunThrid))]
[RequireComponent(typeof(RushAttack))]
public class FirstBotBoss : BossBase
{
    public GunThrid gunTurn;
    public RushAttack rushAttack;

    private int beforeAct = int.MaxValue;
    private bool startTurn = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(FirstPhazeAttack());
        playableDirector.stopped += OnTimelineStopped;
    }

    IEnumerator FirstPhazeAttack()
    {
        while(currentPhase == 0)
        {
            if(playerInstance == null) playerInstance = PlayerMain.Instance;
            gunTurn.Make();
            yield return new WaitForSeconds(3);
            rushAttack.SetTarget(playerInstance,10,0f);
            yield return new WaitForSeconds(3);
        }
    }

    void OnTimelineStopped(PlayableDirector aDirector)
    {
        if (playableDirector == aDirector)
        {
            if (!startTurn)
            {
                StartCoroutine(FirstPhazeAttack());
                invincible = false;
                startTurn = true;
            }
            else
            {
                startTurn = false;
                gameObject.SetActive(false);
            }
        }
    }

    public override void OnGameFail()
    {
        StopAllCoroutines();
        startTurn = false;
        rushAttack.ResetTurn();
        base.OnGameFail();
    }
}
