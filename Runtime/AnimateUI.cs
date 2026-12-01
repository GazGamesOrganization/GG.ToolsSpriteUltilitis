// AnimateUI depende do DOTween. Projetos sem DOTween definem GGTOOLS_NO_DOTWEEN
// (Player Settings > Scripting Define Symbols) e o resto do pacote compila sem ele.
#if !GGTOOLS_NO_DOTWEEN
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;

namespace GGTools.UIAnimate
{
    public class AnimateUI : MonoBehaviour
    {
        [Header("General Settings")]
        public bool playOnEnable = true;
        public bool playOnAwake = false;
        public float duration = 0.5f;
        public float fadeDuration = 0.5f;
        public float delay = 0f;
        public bool useFade = true;
        public UnityEvent onStart, onComplete;
        public AnimationType animationType = AnimationType.None;

        [Header("Slide Settings")]
        public bool slideBounce = false;
        [Range(0f, 0.5f)] public float slideBounceIntensity = 1f;
        public float slideOffset = 50f;
        public DirectionAnimation slideDirection;

        [Header("Scale Settings")]
        public bool scaleBounce = false;
        [Range(0f, 0.5f)] public float scaleBounceIntensity = 1f;
        public bool scaleReverse = false;
        public float scaleReverseStart;

        [Header("Runtime (Read Only)")]
        [SerializeField] private bool isInversed = false;
        [SerializeField] private Vector2 originalAnchoredPosition;
        [SerializeField] private Vector3 originalScale;

        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private float delaySave;

        private Sequence _seq; // controla animações atuais

        void Awake()
        {
            delaySave = delay;
            rectTransform = GetComponent<RectTransform>();
            originalAnchoredPosition = rectTransform != null ? rectTransform.anchoredPosition : (Vector2)transform.localPosition;
            originalScale = transform.localScale;

            if (!useFade) return;

            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
        }

        void Start()
        {
            if (playOnAwake)
                AnimateEnter(); // delay é tratado no sequence
        }

        void OnEnable()
        {
            if (useFade && canvasGroup != null)
                canvasGroup.alpha = 0f;

            if (playOnEnable)
                AnimateEnter(); // delay é tratado no sequence
        }

        void OnDisable()
        {
            KillTweens(false);
        }

        /// <summary>
        /// Plays the configured enter animation based on the selected AnimationType.
        /// </summary>
        public void AnimateEnter()
        {
            if (useFade && canvasGroup != null)
                canvasGroup.alpha = 0f;

            if (animationType == AnimationType.SlideToEnter)
                PlaySlideToEnter();
            else if (animationType == AnimationType.ScaleToEnter)
                PlayScaleToEnter();
        }

        /// <summary>
        /// Animates the object by sliding it into its original position.
        /// When played in inverse mode, the object slides out and is disabled at the end.
        /// </summary>
        public void PlaySlideToEnter(bool inverse = false)
        {
            onStart?.Invoke();
            isInversed = inverse;

            KillTweens(true);

            Vector2 direction = (Vector2)GetSlideDirectionVector(slideDirection);
            Vector2 from = originalAnchoredPosition + direction * slideOffset;

            if (!inverse)
            {
                if (rectTransform != null)
                    rectTransform.anchoredPosition = from;
                else
                    transform.localPosition = (Vector3)from;
            }

            _seq = DOTween.Sequence();
            if (delay > 0f) _seq.AppendInterval(delay);

            // Move
            Tween moveTween;
            if (rectTransform != null)
            {
                moveTween = inverse
                    ? rectTransform.DOAnchorPos(from, duration)
                    : rectTransform.DOAnchorPos(originalAnchoredPosition, duration);
            }
            else
            {
                moveTween = inverse
                    ? transform.DOLocalMove((Vector3)from, duration)
                    : transform.DOLocalMove((Vector3)originalAnchoredPosition, duration);
            }
            ApplySlideEase(moveTween);

            // Fade (em paralelo ao move)
            if (useFade && canvasGroup != null)
            {
                Tween fadeTween = CreateFadeTweenForSlide(inverse);
                _seq.Join(fadeTween);
            }

            _seq.Join(moveTween);

            // Complete
            _seq.OnComplete(() =>
            {
                onComplete?.Invoke();

                if (inverse)
                {
                    gameObject.SetActive(false);

                    if (rectTransform != null)
                        rectTransform.anchoredPosition = originalAnchoredPosition;
                    else
                        transform.localPosition = (Vector3)originalAnchoredPosition;

                    if (useFade && canvasGroup != null)
                        canvasGroup.alpha = 1f;
                }
            });
        }

        /// <summary>
        /// Cancels all active tweens and forces the object into its final visible state.
        /// </summary>
        public void Skip()
        {
            KillTweens(true);

            if (rectTransform != null)
                rectTransform.anchoredPosition = originalAnchoredPosition;
            else
                transform.localPosition = (Vector3)originalAnchoredPosition;

            transform.localScale = Vector3.one;

            if (useFade && canvasGroup != null)
                canvasGroup.alpha = 1f;
        }

        /// <summary>
        /// Animates the object by scaling it to its final size.
        /// The animation can start from zero or from a custom scale value.
        /// </summary>
        void PlayScaleToEnter(bool inverse = false)
        {
            onStart?.Invoke();

            KillTweens(true);

            bool scale = inverse ? scaleReverse : !scaleReverse;

            Vector3 startScale = Vector3.one * scaleReverseStart;
            Vector3 from = scale ? startScale : Vector3.zero;
            Vector3 to = Vector3.one;

            transform.localScale = from;

            _seq = DOTween.Sequence();
            if (delay > 0f) _seq.AppendInterval(delay);

            Tween scaleTween = transform.DOScale(to, duration);
            ApplyScaleEase(scaleTween);

            _seq.Join(scaleTween);

            if (useFade && canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                Tween fadeTween = canvasGroup.DOFade(1f, fadeDuration);
                _seq.Join(fadeTween);
            }

            _seq.OnComplete(() => { onComplete?.Invoke(); });
        }

        AnimationCurve CreateCustomBounceCurve(float intensity)
        {
            float overshoot = Mathf.Lerp(0f, 0.3f, intensity);
            float time = 1f;

            Keyframe[] keys = new Keyframe[4];
            keys[0] = new Keyframe(0f, 0f, 0f, 0f);
            keys[1] = new Keyframe(0.6f * time, 1f + overshoot, 0f, 0f);
            keys[2] = new Keyframe(0.8f * time, 0.98f, 0f, 0f);
            keys[3] = new Keyframe(time, 1f, 0f, 0f);

            return new AnimationCurve(keys);
        }

        Vector3 GetSlideDirectionVector(DirectionAnimation dir)
        {
            switch (dir)
            {
                case DirectionAnimation.Right: return Vector3.right;
                case DirectionAnimation.Left: return Vector3.left;
                case DirectionAnimation.Up: return Vector3.up;
                case DirectionAnimation.Down: return Vector3.down;
                default: return Vector3.zero;
            }
        }

        void ApplySlideEase(Tween tween)
        {
            if (slideBounce)
            {
                AnimationCurve bounceCurve = CreateCustomBounceCurve(slideBounceIntensity);
                tween.SetEase(bounceCurve);
            }
            else
            {
                tween.SetEase(Ease.Linear);
            }
        }

        Tween CreateFadeTweenForSlide(bool inverse)
        {
            if (canvasGroup == null) return null;

            if (inverse)
            {
                canvasGroup.alpha = 1f;
                return canvasGroup.DOFade(0f, fadeDuration);
            }
            else
            {
                canvasGroup.alpha = 0f;
                return canvasGroup.DOFade(1f, fadeDuration);
            }
        }

        void ApplyScaleEase(Tween tween)
        {
            if (scaleBounce)
            {
                AnimationCurve bounceCurve = CreateCustomBounceCurve(scaleBounceIntensity);
                tween.SetEase(bounceCurve);
            }
            else
            {
                tween.SetEase(Ease.Linear);
            }
        }

        void KillTweens(bool complete)
        {
            if (_seq != null)
            {
                _seq.Kill(complete);
                _seq = null;
            }

            // Segurança extra: mata tweens do alvo
            if (complete)
            {
                DOTween.Kill(transform, true);
                if (canvasGroup != null) DOTween.Kill(canvasGroup, true);
            }
            else
            {
                DOTween.Kill(transform);
                if (canvasGroup != null) DOTween.Kill(canvasGroup);
            }
        }
    }

    public enum DirectionAnimation
    {
        None,
        Right,
        Left,
        Up,
        Down
    }

    public enum AnimationType
    {
        None,
        SlideToEnter,
        ScaleToEnter
    }
}
#endif
