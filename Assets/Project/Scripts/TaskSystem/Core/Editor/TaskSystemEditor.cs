#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace TaskSystem
{

    [CustomEditor(typeof(TaskSystem))]
    public class TaskSystemSingleTaskEditor : Editor
    {
        private int _taskIndex;
        private string _selectedTaskIndexPrefKey = "SelectedTaskIndex";
        private TaskSystem _taskSystem;

        private void OnEnable()
        {
            if (EditorPrefs.HasKey(_selectedTaskIndexPrefKey))
                _taskIndex = EditorPrefs.GetInt(_selectedTaskIndexPrefKey);

            _taskSystem = (TaskSystem)target;
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            DrawSelectedTask();

            if (GUILayout.Button("SetAudio"))
                _taskSystem.Tasks[_taskIndex].Data.SetAudio();
        }

        private int prevIndex;

        private void DrawSelectedTask()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Task Preview", EditorStyles.boldLabel);

            DrawTaskIndex();

            GUI.enabled = false;
            EditorGUILayout.ObjectField("Task", _taskSystem.Tasks[_taskIndex], typeof(MonoBehaviourTask), allowSceneObjects: false);
            GUI.enabled = true;


            if (_taskSystem.Tasks == null || _taskSystem.Tasks.Count == 0)
            {
                EditorGUILayout.HelpBox("������ ����� ����.", MessageType.Info);
                return;
            }

            if (_taskIndex < 0 || _taskIndex >= _taskSystem.Tasks.Count)
            {
                EditorGUILayout.HelpBox("������������ ������ ������.", MessageType.Warning);
                return;
            }

            var task = _taskSystem.Tasks[_taskIndex];
            if (task == null)
            {
                EditorGUILayout.HelpBox("Task �� ������� ����������� (null).", MessageType.Warning);
                return;
            }

            var data = task.Data;
            if (data == null)
            {
                EditorGUILayout.HelpBox("TaskData �����������.", MessageType.Warning);
                return;
            }

            var taskDataSO = new SerializedObject(task);
            var dataProp = taskDataSO.FindProperty("<Data>k__BackingField");

            if (dataProp != null && dataProp.propertyType == SerializedPropertyType.Generic)
            {
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField("TaskData", EditorStyles.boldLabel);

                taskDataSO.Update();

                var iterator = dataProp.Copy();
                var end = iterator.GetEndProperty();

                iterator.NextVisible(true);

                EditorGUI.indentLevel++;
                while (!SerializedProperty.EqualContents(iterator, end))
                {
                    if (iterator.name == "<AudioDescription>k__BackingField" && data.DisableAudio)
                    {
                        iterator.NextVisible(false);
                        continue;
                    }

                    EditorGUILayout.PropertyField(iterator, true);
                    iterator.NextVisible(false);
                }
                EditorGUI.indentLevel--;

                taskDataSO.ApplyModifiedProperties();
            }
            else
            {
                EditorGUILayout.HelpBox("�� ������� ����� Data-����.", MessageType.Error);
            }
        }

        private void DrawTaskIndex()
        {
            EditorGUILayout.BeginHorizontal();
            _taskIndex = EditorGUILayout.IntField("Task Index", _taskIndex);

            if (GUILayout.Button("-", GUILayout.Width(30)))
                _taskIndex--;

            if (GUILayout.Button("+", GUILayout.Width(30)))
                _taskIndex++;

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);

            if (_taskIndex >= _taskSystem.Tasks.Count)
                _taskIndex = 0;
            else if (_taskIndex < 0)
                _taskIndex = _taskSystem.Tasks.Count - 1;

            if (prevIndex != _taskIndex)
                EditorPrefs.SetInt(_selectedTaskIndexPrefKey, _taskIndex);
            prevIndex = _taskIndex;
        }
    }
}
#endif