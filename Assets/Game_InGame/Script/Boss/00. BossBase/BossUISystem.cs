using DamageNumbersPro;
using DG.Tweening;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.UI;
using static DamageCalculator;
using EnumTypes;

public class BossUISystem : MonoBehaviour
{
    [Header("보스 슬라이더")]
    [SerializeField] private GameObject bossSliderObject; // 흔들림 효과 구현 용도
    [SerializeField] private Slider HPSlider;       // 원본 HP
    [SerializeField] private Slider fadeHPSlider;   // 잔상 HP
    [SerializeField] private float HPFadeTime = 0.5f; // 잔상 HP가 내려가는 속도
    [SerializeField] private float delayBeforeFade = 0.1f; // 0.1초 후 잔상 HP 감소 시작

    private float fadeTimer = 0f;
    private bool isFading = false;


    private void Update()
    {
        if (isFading)
        {
            fadeTimer -= Time.deltaTime;
            if (fadeTimer <= 0)
            {
                // 잔상 HP 서서히 감소
                fadeHPSlider.value = Mathf.Lerp(
                    fadeHPSlider.value,
                    HPSlider.value,
                    Time.deltaTime * (1f / HPFadeTime)
                );

                // 거의 같아지면 종료
                if (Mathf.Abs(fadeHPSlider.value - HPSlider.value) < 0.01f)
                {
                    fadeHPSlider.value = HPSlider.value;
                    isFading = false;
                }
            }
        }
    }

    // 처음 설정
    public void SetHP(int current, int max)
    {
        HPSlider.maxValue = max;
        fadeHPSlider.maxValue = max;

        HPSlider.value = current;
        fadeHPSlider.value = current;
    }

    // 데미지를 받았을 때 호출됨
    public void UpdateHP(int HP, int maxHP, int damage)
    {
        HPSlider.value = HP;

        // 잔상 HP 감소 예약
        fadeTimer = delayBeforeFade;
        isFading = true;

        ShakeUI(damage);
    }

    private void ShakeUI(int damage)
    {
        if (bossSliderObject == null) return;

        Transform t = bossSliderObject.transform;

        // 데미지량에 따른 흔들림 강도만 계산
        float shakeStrength = Mathf.Clamp(damage * 0.05f, 0.3f, damage * 0.03f);
        float shakeDuration = Mathf.Clamp(damage * 0.01f, 0.01f, 3);

        // 기존 트윈이 있다면 종료
        t.DOKill();

        // 단순 흔들림만 적용
        t.DOShakePosition(
            duration: shakeDuration,
            strength: shakeStrength,
            vibrato: 10,
            randomness: 90f,
            fadeOut: true
        ); 
    }



}
