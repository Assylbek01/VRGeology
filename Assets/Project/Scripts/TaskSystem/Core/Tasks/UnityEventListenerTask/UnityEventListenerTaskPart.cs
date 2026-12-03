using System.Linq;
using System;
using System.Reflection;
using UnityEngine.Events;
using System.Collections.Generic;

namespace TaskSystem
{
    public partial class UnityEventListenerTask : MonoBehaviourTask
    {
        private static Dictionary<Type, MethodInfo> methodInfos;
        private static MethodInfo defaultMethod;

        private Delegate _cachedDelegate;
        private MethodInfo _addMethod;
        private MethodInfo _removeMethod;
        private object unityEvent;

        private void Awake()
        {
            if (methodInfos == null)
                InitializeStaticCache();

            InitializeCache();
        }

        private void OnDestroy() => Unsubscribe();

        public void Subscribe() 
        {
            _addMethod.Invoke(unityEvent, new object[] { _cachedDelegate }); 
        }

        public void Unsubscribe()
        {
            _removeMethod.Invoke(unityEvent, new object[] { _cachedDelegate });
        }

        private void InitializeStaticCache()
        {
            var type = GetType();
            methodInfos = new Dictionary<Type, MethodInfo>
                {
                    { typeof(object), type.GetMethod("OnObjectEvent") },
                    { typeof(int), type.GetMethod("OnIntEvent") },
                    { typeof(float), type.GetMethod("OnFloatEvent") },
                    { typeof(bool), type.GetMethod("OnBoolEvent") }
                };

            defaultMethod = type.GetMethod("OnEvent");
        }

        private void InitializeCache()
        {
            var type = TargetObject.GetType();
            var eventProperty = type.GetProperty(TargetEventName);
            unityEvent = eventProperty.GetValue(TargetObject);

            // Получаем параметры события
            var eventType = unityEvent.GetType();
            var invokeMethod = eventType.GetMethod("Invoke");
            var parameters = invokeMethod?.GetParameters();
            var paramTypes = parameters?.Select(p => p.ParameterType).ToArray() ?? Array.Empty<Type>();

            // Ищем подходящий метод для OnEventRaised
            var method = GetSubscriberMethod(parameters);

            // Создаем делегат UnityAction<T...>
            var unityActionType = GetUnityActionType(paramTypes);
            _cachedDelegate = Delegate.CreateDelegate(unityActionType, this, method);

            _addMethod = eventType.GetMethod("AddListener");
            _removeMethod = eventType.GetMethod("RemoveListener");
        }

        private static Type GetUnityActionType(Type[] args)
        {
            return args.Length switch
            {
                0 => typeof(UnityAction),
                1 => typeof(UnityAction<>).MakeGenericType(args),
                2 => typeof(UnityAction<,>).MakeGenericType(args),
                3 => typeof(UnityAction<,,>).MakeGenericType(args),
                4 => typeof(UnityAction<,,,>).MakeGenericType(args),
                _ => throw new NotSupportedException("UnityEvents with more than 4 parameters are not supported")
            };
        }

        private MethodInfo GetSubscriberMethod(ParameterInfo[] parameters)
        {
            switch(parameters.Length)
            {
                case 0:
                    return defaultMethod;
                case 1:
                    return GetOneParameterSubscriberMethod(parameters);
                default:
                    throw new Exception("Not implemented parameters count");
            }
        }

        private MethodInfo GetOneParameterSubscriberMethod(ParameterInfo[] parameters)
        {
            var type = parameters[0].ParameterType;

            if (type.IsClass)
                return methodInfos[typeof(object)];
            else if (type.IsPrimitive)
                return methodInfos[type];

            throw new Exception("Not implemented functionality");
        }


        #region EventHandlers
        public void OnEvent() => OnEventRaised();

        public void OnObjectEvent(object arg) => OnEventRaised();

        public void OnIntEvent(int value) => OnEventRaised();

        public void OnFloatEvent(float value) => OnEventRaised();

        public void OnBoolEvent(bool value) => OnEventRaised();

        #endregion
    }
}