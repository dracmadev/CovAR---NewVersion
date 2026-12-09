using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider), typeof(CanvasGroup))]
public class LoadingSliderBehaviourScript : MonoBehaviour
{
    private const float FadeDuration = 0.3f;
    private const float StepDuration = 0.15f;
    private const float DriftDuration = 5f;
    private const float DriftAmount = 0.02f;

    private static readonly Vector2[] StepRanges =
    {
        new Vector2(0.10f, 0.25f), // 1. Comença el login
        new Vector2(0.40f, 0.65f), // 2. Companyia identificada
        new Vector2(1f, 1f)       // 3. Preparat per entrar a l'escena AR
    };

    private Slider _slider;
    private CanvasGroup _canvasGroup;
    private Tween _fadeTween;
    private Tween _progressTween;
    private int _currentStep;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
        _canvasGroup = GetComponent<CanvasGroup>();

        _slider.interactable = false;
        _slider.wholeNumbers = false;
        _slider.normalizedValue = 0f;

        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    public void StartLoading()
    {
        _progressTween?.Kill();
        _currentStep = 0;
        _slider.normalizedValue = 0f;

        ShowLoadingSlider();
        SetLoadingStep(1);
    }

    public void ShowLoadingSlider()
    {
        _fadeTween?.Kill();
        _fadeTween = _canvasGroup.DOFade(1f, FadeDuration)
            .SetEase(Ease.OutSine)
            .SetUpdate(true);
    }

    public void HideLoadingSlider()
    {
        _progressTween?.Kill();
        _progressTween = null;

        _fadeTween?.Kill();
        _fadeTween = _canvasGroup.DOFade(0f, FadeDuration)
            .SetEase(Ease.InSine)
            .SetUpdate(true);
    }

    public void SetLoadingStep(int step)
    {
        AnimateLoadingStep(step, null);
    }

    public void CompleteLoading(Action onComplete)
    {
        AnimateLoadingStep(StepRanges.Length, onComplete);
    }

    private void AnimateLoadingStep(int step, Action onComplete)
    {
        if (step < 1 || step > StepRanges.Length || step <= _currentStep)
        {
            return;
        }

        _currentStep = step;

        Vector2 range = StepRanges[step - 1];
        float target = Mathf.Max(
            _slider.normalizedValue,
            UnityEngine.Random.Range(range.x, range.y)
        );

        _progressTween?.Kill();

        Sequence progress = DOTween.Sequence();
        progress.SetUpdate(true);

        progress.Append(DOTween.To(
            () => _slider.normalizedValue,
            value => _slider.normalizedValue = value,
            target,
            StepDuration
        ).SetEase(Ease.OutSine));

        if (step < StepRanges.Length)
        {
            progress.Append(DOTween.To(
                () => _slider.normalizedValue,
                value => _slider.normalizedValue = value,
                target + DriftAmount,
                DriftDuration
            ).SetEase(Ease.Linear));
        }

        _progressTween = progress;

        if (step == StepRanges.Length)
        {
            _progressTween.OnComplete(() =>
            {
                _progressTween = null;
                HideLoadingSlider();

                if (onComplete != null)
                {
                    _fadeTween.OnComplete(() => onComplete());
                }
            });
        }
    }

    private void OnDisable()
    {
        _progressTween?.Kill();
        _fadeTween?.Kill();
        _progressTween = null;
        _fadeTween = null;
    }
}