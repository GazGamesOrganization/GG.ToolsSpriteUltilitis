#if !GGTOOLS_NO_DOTWEEN
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
namespace GGTools.UIAnimate
{
    [CustomEditor(typeof(AnimateUI)), CanEditMultipleObjects]
    public class UIAnimateEditor : Editor
    {
        SerializedProperty animationType;

        // General
        SerializedProperty playOnEnable;
        SerializedProperty playOnAwake;
        SerializedProperty duration;
        SerializedProperty fadeDuration;
        SerializedProperty delay;
        SerializedProperty useFade;
        SerializedProperty onComplete;
        SerializedProperty onStart;

        // Slide
        SerializedProperty slideBounce;
        SerializedProperty slideBounceIntensity;
        SerializedProperty slideOffset;
        SerializedProperty slideDirection;

        // Scale
        SerializedProperty scaleBounce;
        SerializedProperty scaleBounceIntensity;
        SerializedProperty scaleReverse;
        SerializedProperty scaleReverseStart;

        void OnEnable()
        {
            if (target == null) return;
            // General
            animationType = serializedObject.FindProperty("animationType");
            playOnEnable = serializedObject.FindProperty("playOnEnable");
            playOnAwake = serializedObject.FindProperty("playOnAwake");
            duration = serializedObject.FindProperty("duration");
            fadeDuration = serializedObject.FindProperty("fadeDuration");
            delay = serializedObject.FindProperty("delay");
            useFade = serializedObject.FindProperty("useFade");
            onComplete = serializedObject.FindProperty("onComplete");
            onStart = serializedObject.FindProperty("onStart");

            // Slide
            slideBounce = serializedObject.FindProperty("slideBounce");
            slideBounceIntensity = serializedObject.FindProperty("slideBounceIntensity");
            slideOffset = serializedObject.FindProperty("slideOffset");
            slideDirection = serializedObject.FindProperty("slideDirection");

            // Scale
            scaleBounce = serializedObject.FindProperty("scaleBounce");
            scaleBounceIntensity = serializedObject.FindProperty("scaleBounceIntensity");
            scaleReverse = serializedObject.FindProperty("scaleReverse");
            scaleReverseStart = serializedObject.FindProperty("scaleReverseStart");
        }

        public override void OnInspectorGUI()
        {
            if (target == null) return;
            
            serializedObject.Update();
        
            EditorGUILayout.PropertyField(playOnEnable);
            EditorGUILayout.PropertyField(playOnAwake);
            EditorGUILayout.PropertyField(duration);
            EditorGUILayout.PropertyField(fadeDuration);
            EditorGUILayout.PropertyField(delay);
            EditorGUILayout.PropertyField(useFade);
            EditorGUILayout.PropertyField(animationType);
            

            EditorGUILayout.Space(10);

            AnimationType animType = (AnimationType)animationType.enumValueIndex;

            switch (animType)
            {
                case AnimationType.SlideToEnter:
                    //EditorGUILayout.LabelField("Slide Settings", EditorStyles.boldLabel);
                    EditorGUILayout.PropertyField(slideBounce);
                    EditorGUILayout.PropertyField(slideBounceIntensity);
                    EditorGUILayout.PropertyField(slideOffset);
                    EditorGUILayout.PropertyField(slideDirection);
                    break;

                case AnimationType.ScaleToEnter:
                   // EditorGUILayout.LabelField("Scale Settings", EditorStyles.boldLabel);
                    EditorGUILayout.PropertyField(scaleBounce);
                    EditorGUILayout.PropertyField(scaleBounceIntensity);
                    EditorGUILayout.PropertyField(scaleReverse);
                    EditorGUILayout.PropertyField(scaleReverseStart);
                    break;

                case AnimationType.None:
                default:
                    EditorGUILayout.HelpBox("Selecione um tipo de animação para exibir as configurações.", MessageType.Info);
                    break;
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.PropertyField(onComplete);
            EditorGUILayout.PropertyField(onStart);

            serializedObject.ApplyModifiedProperties();
        }

        
    }
    #endif
}
#endif
