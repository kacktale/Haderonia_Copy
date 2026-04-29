using UnityEngine;

public class Tenticle : MonoBehaviour
{
    [SerializeField] private float riseSpeed = 12f;
    [SerializeField] private float riseHeight = 1f;
    public float disappearTime = 2f;
    public float currentTime;
    public bool goStrait = true;
    private Vector3 startPos;
    private Vector3 targetPos;
    private bool isRiseInitialized;

    // 스폰 직후 호출되어 상승 시작점/목표점을 설정하고 상승 상태를 활성화한다.
    public void InitRise()
    {
        startPos = transform.position;
        targetPos = startPos + Vector3.up * riseHeight;
        isRiseInitialized = true;
    }

    // 상승 초기화가 끝난 촉수를 목표 높이까지 부드럽게 올린다.
    private void FixedUpdate()
    {
        if (!isRiseInitialized) return;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * riseSpeed);
    }

    // 활성화 시간을 누적하고 수명이 끝나면 풀로 반환한다.
    private void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime > disappearTime)
        {
            gameObject.SetActive(false);
        }
    }

    // 비활성화 시 런타임 상태를 초기화해 다음 재사용 시 오동작을 방지한다.
    private void OnDisable()
    {
        currentTime = 0;
        goStrait = true;
        isRiseInitialized = false;
    }
}
