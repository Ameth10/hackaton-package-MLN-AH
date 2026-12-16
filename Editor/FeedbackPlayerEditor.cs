using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MLNFeedbacks.Editor
{
    // Inspector du Feedback Player : une case par type de feedback, puis les réglages des feedbacks cochés.
    [CustomEditor(typeof(FeedbackPlayer))]
    public class FeedbackPlayerEditor : UnityEditor.Editor
    {
        static readonly string[] FamilyOrder = { "Transforms", "Matériau", "VFX et son" };
        static List<Type> _feedbackTypes;

        SerializedProperty _feedbacks, _onPlay;

        // Tous les feedbacks du projet, y compris ceux créés par un développeur.
        static List<Type> FeedbackTypes =>
            _feedbackTypes ??= TypeCache.GetTypesDerivedFrom<Feedback>()
                .Where(t => !t.IsAbstract && !t.IsGenericType && t.IsSerializable && t.GetConstructor(Type.EmptyTypes) != null)
                .OrderBy(t => FamilyRank(Family(t))).ThenBy(DisplayName)
                .ToList();

        void OnEnable()
        {
            _feedbacks = serializedObject.FindProperty(nameof(FeedbackPlayer.feedbacks));
            _onPlay = serializedObject.FindProperty(nameof(FeedbackPlayer.onPlay));
        }

        public override void OnInspectorGUI()
        {
            var player = (FeedbackPlayer)target;

            if (player.GetComponentInChildren<Collider>() == null)
                EditorGUILayout.HelpBox("Pour le clic, l'objet a besoin d'un Collider.", MessageType.Warning);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Feedbacks", EditorStyles.boldLabel);
            if (targets.Length > 1)
                EditorGUILayout.HelpBox("Sélectionne un seul objet pour cocher ses feedbacks.", MessageType.Info);
            else
                DrawToggles(player);

            serializedObject.Update();
            DrawSettings(player);
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(_onPlay, new GUIContent("Événement On Play"));
            serializedObject.ApplyModifiedProperties();

            DrawTestButtons();
        }

        void DrawToggles(FeedbackPlayer player)
        {
            string currentFamily = null;
            foreach (Type type in FeedbackTypes)
            {
                if (Family(type) != currentFamily)
                {
                    currentFamily = Family(type);
                    EditorGUILayout.LabelField(currentFamily, EditorStyles.miniBoldLabel);
                }

                bool present = player.feedbacks.Any(f => f != null && f.GetType() == type);
                bool wanted = EditorGUILayout.ToggleLeft("   " + DisplayName(type), present);
                if (wanted == present)
                    continue;

                Undo.RecordObject(player, wanted ? "Ajouter un feedback" : "Retirer un feedback");
                if (wanted)
                    player.feedbacks.Add((Feedback)Activator.CreateInstance(type));
                else
                    player.feedbacks.RemoveAll(f => f != null && f.GetType() == type);
                EditorUtility.SetDirty(player);
                PrefabUtility.RecordPrefabInstancePropertyModifications(player);

                if (wanted)
                {
                    serializedObject.Update();
                    _feedbacks.GetArrayElementAtIndex(_feedbacks.arraySize - 1).isExpanded = true;
                    serializedObject.ApplyModifiedPropertiesWithoutUndo();
                }
                GUIUtility.ExitGUI();
            }
        }

        void DrawSettings(FeedbackPlayer player)
        {
            for (int i = 0; i < _feedbacks.arraySize; i++)
            {
                Feedback feedback = i < player.feedbacks.Count ? player.feedbacks[i] : null;
                if (feedback == null)
                    continue;

                SerializedProperty element = _feedbacks.GetArrayElementAtIndex(i);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                element.isExpanded = EditorGUILayout.Foldout(element.isExpanded, DisplayName(feedback.GetType()), true, EditorStyles.foldoutHeader);
                if (element.isExpanded)
                {
                    EditorGUI.indentLevel++;
                    SerializedProperty child = element.Copy();
                    SerializedProperty end = element.GetEndProperty();
                    for (bool more = child.NextVisible(true); more && !SerializedProperty.EqualContents(child, end); more = child.NextVisible(false))
                        EditorGUILayout.PropertyField(child, true);
                    EditorGUI.indentLevel--;
                }

                string problem = feedback.ConfigurationProblem(player.gameObject);
                if (problem != null)
                    EditorGUILayout.HelpBox(problem, MessageType.Warning);
                EditorGUILayout.EndVertical();
            }
        }

        void DrawTestButtons()
        {
            EditorGUILayout.Space();
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Passe en mode Play pour tester les feedbacks.", MessageType.Info);
                return;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Tester"))
                    foreach (UnityEngine.Object t in targets)
                        ((FeedbackPlayer)t).Play();
                if (GUILayout.Button("Arrêter"))
                    foreach (UnityEngine.Object t in targets)
                        ((FeedbackPlayer)t).Stop();
            }
        }

        static FeedbackNameAttribute Info(Type type) =>
            (FeedbackNameAttribute)Attribute.GetCustomAttribute(type, typeof(FeedbackNameAttribute));

        // Le nom de [FeedbackName], sinon celui de la classe sans « Feedback » (SpinFeedback → Spin).
        static string DisplayName(Type type) =>
            Info(type)?.Name ?? ObjectNames.NicifyVariableName(type.Name.Replace("Feedback", ""));

        static string Family(Type type) => Info(type)?.Family ?? "Autres";

        static int FamilyRank(string family)
        {
            int index = Array.IndexOf(FamilyOrder, family);
            return index >= 0 ? index : FamilyOrder.Length;
        }
    }
}
