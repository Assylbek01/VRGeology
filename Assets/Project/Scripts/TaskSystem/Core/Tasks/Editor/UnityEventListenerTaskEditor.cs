#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace TaskSystem
{
    [CustomEditor(typeof(UnityEventListenerTask), true)]
    public class UnityEventListenerTaskEditor : Editor
    {
        private int _selectedEventIndex = -1;
        private MonoBehaviour targetObject;

        private PropertyInfo targetEventInfo;
        private PropertyInfo targetObjectInfo;
        private UnityEventListenerTask task;
        private string[] _targetEvents;

        private SerializedProperty dataProp;
        private SerializedProperty activatablesProp;
        private SerializedProperty isRaisedProp;

        private void OnEnable()
        {
            task = (UnityEventListenerTask)target;
            targetObjectInfo = task.GetType().GetProperty("TargetObject");
            targetEventInfo = task.GetType().GetProperty("TargetEventName");

            targetObject = task.TargetObject;

            dataProp = serializedObject.FindProperty("<Data>k__BackingField");
            activatablesProp = serializedObject.FindProperty("_activatables");
            isRaisedProp = serializedObject.FindProperty("<IsRaised>k__BackingField");

            TryInitializeTargetEvents();
        }

        public override void OnInspectorGUI()
        {
            GUI.enabled = false;
            EditorGUILayout.ObjectField("Script:", MonoScript.FromMonoBehaviour((UnityEventListenerTask)target), typeof(UnityEventListenerTask), false);
            GUI.enabled = true;

            serializedObject.Update();
            EditorGUILayout.PropertyField(dataProp);
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(activatablesProp, includeChildren: true);
            EditorGUILayout.PropertyField(isRaisedProp);
            serializedObject.ApplyModifiedProperties();

            var prevTargetObject = targetObject;
            targetObject = (MonoBehaviour)EditorGUILayout.ObjectField("Target Object", targetObject, typeof(MonoBehaviour), allowSceneObjects: true);

            if (prevTargetObject != targetObject)
            {
                targetObjectInfo.SetValue(task, targetObject);
                TryInitializeTargetEvents();
            }

            if (_targetEvents != null)
            {
                var prevSelectedEventIndex = _selectedEventIndex;
                _selectedEventIndex = EditorGUILayout.Popup("EventName", _selectedEventIndex, _targetEvents);

                if (prevSelectedEventIndex != _selectedEventIndex)
                {
                    targetEventInfo.SetValue(task, _targetEvents[_selectedEventIndex]);
                }
            }
        }

        private void TryInitializeTargetEvents()
        {
            if (targetObject != null)
            {
                var type = targetObjectInfo.GetValue(task).GetType();
                _targetEvents = type.GetProperties()
                    .Where(p => !Attribute.IsDefined(p, typeof(ObsoleteAttribute)))
                    .Where(p => p.GetValue(targetObject) is UnityEventBase)
                    .Select(p => p.Name).ToArray();

                if (_selectedEventIndex == -1)
                    _selectedEventIndex = Array.IndexOf(_targetEvents, task.TargetEventName);
            }
        }
    }
}
#endif