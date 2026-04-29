using UnityEngine;

public class StraitAttack : MonoBehaviour
{
    private const int TenticleDirectionCount = 4;
    private const float AngleStep = 90f;
    private const float SpawnYOffset = -0.48f;

    public float startAttackTime = 1.2f;
    public float currentTime;
    public float stopAttackTime = 1f;
    [Header("Tenticle Spawn Length")]
    [SerializeField] private float startSpawnLength = 1f;
    [SerializeField] private float maxSpawnLength = 4.5f;
    [SerializeField] private float spawnLengthExpandSpeed = 6f;
    [Header("Warning Scale")]
    [SerializeField] private float warningWidth = 2f;
    [SerializeField] private float warningLengthMultiplier = 1f;
    [Header("Tenticle Spawn Sync")]
    [SerializeField] private float spawnDistanceStep = 0.35f;
    [SerializeField] private float minSpawnInterval = 0.02f;

    private float currentAngle;
    private bool isAttackCycleRunning;
    private float currentLineDistance;
    private float spawnTimer;
    private float spawnInterval;

    // 공격 사이클 진행 상태 갱신 && 공격 구간에서 촉수 스폰
    private void Update()
    {
        if (!isAttackCycleRunning) return;

        currentTime += Time.deltaTime;
        float attackEndTime = startAttackTime + stopAttackTime;
        if (currentTime >= startAttackTime && currentTime < attackEndTime)
        {
            UpdateAttackPhase();
        }

        if (currentTime >= attackEndTime)
        {
            isAttackCycleRunning = false;
        }
    }

    // 공격을 중단 및 다음 패턴 시간,거리,스폰 타이머 초기화
    public void StopAttackCycle()
    {
        isAttackCycleRunning = false;
        currentLineDistance = GetScaledStartLength();
        currentTime = 0;
        spawnTimer = 0;
    }

    // 4방향 경고를 생성 후 경고 종료 직후 공격 스폰 변수 동기화
    public void MakeWarningSign(float startAngle = 0)
    {
        currentAngle = startAngle;
        float finalSpawnLength = GetSpawnLengthAtTime(stopAttackTime);
        for (int i = 0; i < TenticleDirectionCount; i++)
        {
            GameObject warning = ObjectPool.instance.FindObj(PoolEnum.WarningObj);
            warning.transform.position = transform.position + new Vector3(0, SpawnYOffset, 0);
            float angle = GetLineAngle(i);
            warning.transform.rotation = Quaternion.Euler(90, 0, angle);
            warning.transform.localScale = new Vector3(warningWidth, finalSpawnLength, 1f);

            WarningSign warningSc = warning.GetComponent<WarningSign>();
            warningSc.warningTime = startAttackTime;
        }
        currentTime = 0;
        currentLineDistance = GetScaledStartLength();
        spawnInterval = CalculateSpawnInterval();
        spawnTimer = spawnInterval;
        isAttackCycleRunning = true;
    }

    // 공격 시간 기준 현재 촉수 도달 거리 계산
    private float GetSpawnLengthAtTime(float elapsedAttackTime)
    {
        return Mathf.Min(GetScaledStartLength() + elapsedAttackTime * GetScaledExpandSpeed(), GetScaledMaxLength());
    }

    // 거리 단위 간격을 시간 간격으로 변환
    private float CalculateSpawnInterval()
    {
        float scaledExpandSpeed = GetScaledExpandSpeed();
        if (scaledExpandSpeed <= 0f) return minSpawnInterval;
        return Mathf.Max(spawnDistanceStep / scaledExpandSpeed, minSpawnInterval);
    }

    // 보스에서부터 얼마나 멀리 떨어져서 스폰할지 결정
    private float GetScaledStartLength() => startSpawnLength * warningLengthMultiplier;
    // 스폰 길이 동기화
    private float GetScaledMaxLength() => maxSpawnLength * warningLengthMultiplier;
    // 스폰 속도 동기화
    private float GetScaledExpandSpeed() => spawnLengthExpandSpeed * warningLengthMultiplier;
    // 배치 각도 조정
    private float GetLineAngle(int index) => AngleStep * index + currentAngle;

    private void UpdateAttackPhase()
    {
        float elapsedAttackTime = currentTime - startAttackTime;
        currentLineDistance = GetSpawnLengthAtTime(elapsedAttackTime);

        spawnTimer += Time.deltaTime;
        while (spawnTimer >= spawnInterval)
        {
            ShootTenticle();
            spawnTimer -= spawnInterval;
        }
    }

    // 촉수 스폰
    public void ShootTenticle()
    {
        for (int i = 0; i < TenticleDirectionCount; i++)
        {
            GameObject tenticle = ObjectPool.instance.FindObj(PoolEnum.Tenticle);
            float angle = GetLineAngle(i);

            Vector3 lineDir = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            Vector3 spawnPos = transform.position + lineDir * currentLineDistance;
            spawnPos.y = transform.position.y + SpawnYOffset;

            tenticle.transform.position = spawnPos;
            tenticle.transform.rotation = Quaternion.Euler(0, angle, -90);
            tenticle.GetComponent<Tenticle>().InitRise();
        }
    }
}
