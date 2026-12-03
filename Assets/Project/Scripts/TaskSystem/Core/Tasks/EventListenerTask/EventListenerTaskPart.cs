using System.Collections.Generic;
using System.Reflection;
using System;
using UnityEngine;

namespace TaskSystem
{
    public partial class EventListenerTask : MonoBehaviourTask
    {
        private static Dictionary<Type, MethodInfo> methodInfos;
        private static MethodInfo defaultMethod;
        private static PropertyInfo propertyInfo;

        private EventInfo eventInfo;
        private Delegate listenerDelegate;

        private void Awake()
        {
            if(methodInfos == null)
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
                propertyInfo = type.GetProperty("TargetObject");
            }
            
            CreateDelegate();
        }

        private void CreateDelegate()
        {
            var realType = propertyInfo.GetValue(this).GetType();
            eventInfo = realType.GetEvent(TargetEventName);
            var invokeMethod = eventInfo.EventHandlerType.GetMethod("Invoke")!;

            ParameterInfo[] parameters = invokeMethod.GetParameters();
            MethodInfo subscribeMethodInfo = GetSubscriber(parameters);

            if (subscribeMethodInfo == null)
            {
                Debug.LogError("Subscriber method not found");
                return;
            }

            listenerDelegate = Delegate.CreateDelegate(eventInfo.EventHandlerType, this, subscribeMethodInfo);
        }

        private void Subscribe() => eventInfo.AddEventHandler(TargetObject, listenerDelegate);

        private void Unsubscribe() => eventInfo.RemoveEventHandler(TargetObject, listenerDelegate);

        private static MethodInfo GetSubscriber(ParameterInfo[] parameters)
        {
            return parameters.Length switch
            {
                0 => defaultMethod,
                1 => GetOneParameterSubscriber(parameters),
                _ => throw new Exception($"Not implemented parameters count")
            };
        }

        private static MethodInfo GetOneParameterSubscriber(ParameterInfo[] parameters)
        {
            var type = parameters[0].ParameterType;

            if (type.IsClass)
            {
                return methodInfos[typeof(object)];
            }

            if (type.IsPrimitive && methodInfos.TryGetValue(type, out var methodInfo))
            {
                return methodInfo;
            }

            throw new Exception($"There is no subscriber method for {type}");
        }

        #region EventHandlers
        public void OnEvent()  => OnEventRaised();

        public void OnObjectEvent(object arg) => OnEventRaised();

        public void OnIntEvent(int value) => OnEventRaised();

        public void OnFloatEvent(float value) => OnEventRaised();

        public void OnBoolEvent(bool value) => OnEventRaised();

        #endregion
    }
}