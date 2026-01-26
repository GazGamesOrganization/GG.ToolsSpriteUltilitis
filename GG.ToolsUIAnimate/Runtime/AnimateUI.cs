using UnityEngine;
using UnityEngine.Events;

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
        [SerializeField] private Vector3 originalPosition;
        [SerializeField] private Vector3 originalScale;

        private CanvasGroup canvasGroup;
        private float delaySave;

        void Awake()
        {
            delaySave = delay;
            originalPosition = transform.localPosition;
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
                Invoke(nameof(AnimateEnter), delay);
        }

        void OnEnable()
        {
            if (useFade && canvasGroup != null)
                canvasGroup.alpha = 0f;

            if (playOnEnable)
                Invoke(nameof(AnimateEnter), delay);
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
        /// <param name="inverse">
        /// Plays the animation in reverse when set to true.
        /// </param>
        public void PlaySlideToEnter(bool inverse = false)
        {
            onStart?.Invoke();
            isInversed = inverse;

            Vector3 direction = GetSlideDirectionVector(slideDirection);
            Vector3 from = originalPosition + direction * slideOffset;

            if (!inverse)
                transform.localPosition = from;

            LTDescr tween;
            if (inverse)
            {
                tween = LeanTween.moveLocal(gameObject, from, duration).setOnComplete(() =>
                {
                    onComplete?.Invoke();
                    gameObject.SetActive(false);
                    transform.localPosition = originalPosition;

                    if (useFade && canvasGroup != null)
                        canvasGroup.alpha = 1f;
                });
            }
            else
            {
                tween = LeanTween.moveLocal(gameObject, originalPosition, duration).setOnComplete(() =>
                {
                    onComplete?.Invoke();
                });
            }

            ApplySlideEase(tween);

            if (useFade && canvasGroup != null)
                PlayFadeForSlide(inverse);
        }

        /// <summary>
        /// Cancels all active tweens and forces the object into its final visible state.
        /// </summary>
        public void Skip()
        {
            LeanTween.cancel(gameObject, true);
            transform.localPosition = originalPosition;
            transform.localScale = Vector3.one;

            if (useFade && canvasGroup != null)
                canvasGroup.alpha = 1f;
        }

        /// <summary>
        /// Animates the object by scaling it to its final size.
        /// The animation can start from zero or from a custom scale value.
        /// </summary>
        /// <param name="inverse">
        /// Plays the animation in reverse when set to true.
        /// </param>
        void PlayScaleToEnter(bool inverse = false)
        {
            onStart?.Invoke();

            bool scale = inverse ? scaleReverse : !scaleReverse;

            Vector3 startScale = Vector3.one * scaleReverseStart;
            Vector3 from = scale ? startScale : Vector3.zero;
            Vector3 to = Vector3.one;

            transform.localScale = from;

            LTDescr tween = LeanTween.scale(gameObject, to, duration).setOnComplete(() =>
            {
                onComplete?.Invoke();
            });

            ApplyScaleEase(tween);

            if (useFade && canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                LeanTween.alphaCanvas(canvasGroup, 1f, duration);
            }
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


        void ApplySlideEase(LTDescr tween)
        {
            if (slideBounce)
            {
                AnimationCurve bounceCurve = CreateCustomBounceCurve(slideBounceIntensity);
                tween.setEase(bounceCurve);
            }
            else
            {
                tween.setEase(LeanTweenType.linear);
            }
        }

        void PlayFadeForSlide(bool inverse)
        {
            if (inverse)
            {
                canvasGroup.alpha = 1f;
                LeanTween.alphaCanvas(canvasGroup, 0f, fadeDuration);
            }
            else
            {
                canvasGroup.alpha = 0f;
                LeanTween.alphaCanvas(canvasGroup, 1f, fadeDuration);
            }
        }

        void ApplyScaleEase(LTDescr tween)
        {
            if (scaleBounce)
            {
                AnimationCurve bounceCurve = CreateCustomBounceCurve(scaleBounceIntensity);
                tween.setEase(bounceCurve);
            }
            else
            {
                tween.setEase(LeanTweenType.linear);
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
