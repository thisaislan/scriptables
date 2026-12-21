using UnityEngine;
using System;
using System.Collections.Generic;
using Thisaislan.Scriptables.Interfaces;
using Thisaislan.Scriptables.Statics;

#if UNITY_EDITOR
using Thisaislan.Scriptables.Editor.Utilities;
using Thisaislan.Scriptables.Editor.Abstracts;
#endif

namespace Thisaislan.Scriptables.Abstracts
{
#if UNITY_EDITOR
    /// <summary>
    /// A ScriptableObject-based reactive data container that stores a value and notifies subscribers when it changes.
    /// </summary>
    /// <typeparam name="T">The type of data stored and observed by this reactive property</typeparam>
    public abstract class ScriptableReactive<T> : ReactiveEditorDebuggableScriptable,
        ISettable<T>, ISilentSettable<T>, IResettable, IEmitable, ISubscribable<T>, IBeforeSubscribable<T>, IChangedSubscribable<T>, IPinnable
#else
    /// <summary>
    /// A ScriptableObject-based reactive data container that stores a value and notifies subscribers when it changes.
    /// </summary>
    /// <typeparam name="T">The type of data stored and observed by this reactive property</typeparam>
    public abstract class ScriptableReactive<T> : ScriptableObject,
        ISettable<T>, ISilentSettable<T>, IResettable, IEmitable, ISubscribable<T>, IBeforeSubscribable<T>, IChangedSubscribable<T>, IPinnable
#endif
    {   
#if UNITY_EDITOR
        private const string NoSubscribersEditorMessage = "No subscribers registered for {0}";
        private const string NestedSetEditorMessage = "{0} - Set called while a change is in progress. The value was queued and will be applied after the current change finishes.";
        private const string RuntimeDataTooltip = "Data used only at runtime. It is reset when exiting Play Mode.";

        /// <summary>
        /// Add a note to describe this Scriptable's role. Only appears in the Editor.
        /// </summary>
        [SerializeField]
        internal string description = string.Empty;

        /// <summary>
        /// When enabled, logs major scriptable events such as data changes, emissions (for reactive types), and pinning operations. 
        /// Useful for monitoring changes and events during development.
        /// </summary>
        [SerializeField]
        internal bool trackActivity = false;

        /// <summary>
        /// Editor-only data used as the previous value when emitting by hand from the inspector.
        /// It is reset together with the runtime data.
        /// </summary>
        [SerializeField]
        private T previousData;
#endif
        private Action<T> callbacks;
        private Action<T, T> beforeCallbacks;
        private Action<T, T> changedCallbacks;
        private bool isSetting;
        private readonly Queue<T> pendingData = new Queue<T>();

        [SerializeField]
#if UNITY_EDITOR
        [Tooltip(RuntimeDataTooltip)]
#endif
        private T runtimeData;

        /// <summary>
        /// Gets the runtime data. Automatically initializes a new instance if null.
        /// </summary>
        public T Data
        {
            get
            {
                if (runtimeData == null)
                {
                    Reset();
                }
                
                return runtimeData;
            }
        }

        /// <summary>
        /// Assigns a new value to the reactive data without triggering the change event.
        /// </summary>
        /// <param name="data">The value to set without notifying subscribers</param>
        public void SetSilently(T data)
        {
#if UNITY_EDITOR
            if (trackActivity)
            {
                Printer.PrintData($"{name} - {nameof(SetSilently)}", data);
            }
#endif
            runtimeData = data;
        }

        /// <summary>
        /// Sets the data and triggers observer notifications, in this order:
        /// before subscribers, assignment, changed subscribers, then subscribers.
        /// If called while a change is in progress (from one of the subscribers), the value is queued
        /// and applied, in order, after the current change finishes. Until then, <see cref="Data"/> keeps the current value.
        /// </summary>
        /// <param name="data">New data to set</param>
        public void Set(T data)
        {
#if UNITY_EDITOR
            if (trackActivity)
            {
                Printer.PrintData($"{name} - {nameof(Set)}", data);
            }
#endif
            if (isSetting)
            {
#if UNITY_EDITOR
                Printer.PrintMessage(string.Format(NestedSetEditorMessage, name));
#endif
                pendingData.Enqueue(data);

                return;
            }

            isSetting = true;

            try
            {
                ApplyData(data);

                while (pendingData.Count > 0)
                {
                    ApplyData(pendingData.Dequeue());
                }
            }
            finally
            {
                pendingData.Clear();
                isSetting = false;
            }
        }

        /// <summary>
        /// Subscribes a callback to be invoked when the event is triggered.
        /// </summary>
        /// <param name="callback">
        /// The delete (callback) to register. This should be a parameterless void method 
        /// that will execute when the event is emitted.
        /// </param>
        public void Subscribe(Action<T> callback)
        {
            callbacks += callback;
        }

        /// <summary>
        /// Unregisters a previously subscribed callback from the event notification system.
        /// </summary>
        /// <param name="callback">
        /// The delegate (callback) to remove from the invocation list.
        /// This should match exactly the method that was originally subscribed.
        /// </param>
        public void Unsubscribe(Action<T> callback)
        {
            callbacks -= callback;
        }

        /// <summary>
        /// Subscribes a callback invoked before the data changes.
        /// The first parameter is the current data, still the old value while the callback runs. The second is the incoming data.
        /// </summary>
        /// <param name="callback">The callback to register.</param>
        public void SubscribeBefore(Action<T, T> callback)
        {
            beforeCallbacks += callback;
        }

        /// <summary>
        /// Unregisters a callback previously subscribed with <see cref="SubscribeBefore"/>.
        /// </summary>
        /// <param name="callback">The callback to remove.</param>
        public void UnsubscribeBefore(Action<T, T> callback)
        {
            beforeCallbacks -= callback;
        }

        /// <summary>
        /// Subscribes a callback invoked after the data changes.
        /// The first parameter is the previous data, the second is the current data.
        /// </summary>
        /// <param name="callback">The callback to register.</param>
        public void SubscribeChanged(Action<T, T> callback)
        {
            changedCallbacks += callback;
        }

        /// <summary>
        /// Unregisters a callback previously subscribed with <see cref="SubscribeChanged"/>.
        /// </summary>
        /// <param name="callback">The callback to remove.</param>
        public void UnsubscribeChanged(Action<T, T> callback)
        {
            changedCallbacks -= callback;
        }

        /// <summary>
        /// Applies one change: runs the before subscribers, assigns the data,
        /// runs the changed subscribers, then runs the subscribers.
        /// </summary>
        /// <param name="data">The incoming data</param>
        private void ApplyData(T data)
        {
            T previous = Data;

            beforeCallbacks?.Invoke(previous, data);
            runtimeData = data;
            changedCallbacks?.Invoke(previous, Data);

#if UNITY_EDITOR
            TrackableEmit(false);
#else
            Emit();
#endif
        }

        /// <summary>
        /// Resets the data to a new default instance.
        /// </summary>
        public virtual void Reset()
        {
            runtimeData = default;
        }

        /// <summary>
        /// Notifies the subscribers with the current data. Does not run the before or changed subscribers, because no value changes.
        /// </summary>
        public void Emit()
        {
#if UNITY_EDITOR
            TrackableEmit(true);
#else
            callbacks?.Invoke(Data);
#endif
        }

        /// <summary>
        /// Keeps the ScriptableObject alive by adding it to the reference list
        /// </summary>
        public void Pin()
        {
#if UNITY_EDITOR
            if (trackActivity)
            {
                Printer.PrintData($"{name} - {nameof(Pin)}", runtimeData);
            }
#endif
            ReferenceKeeper.Keep(this);
        }
        
        /// <summary>
        /// Releases the ScriptableObject by removing it from the reference list
        /// </summary>
        public void Unpin()
        {
#if UNITY_EDITOR
            if (trackActivity)
            {
                Printer.PrintData($"{name} - {nameof(Unpin)}", runtimeData);
            }
#endif
            ReferenceKeeper.Unkeep(this);
        }

#if UNITY_EDITOR
        /// <summary>
        /// Resets runtime data to a copy of the current editor data.
        /// Called when entering play mode or when explicitly resetting.
        /// </summary>
        internal override void ResetRuntimeDataEditorOnly()
        {
            runtimeData = default;
            previousData = default;
        }

        /// <summary>
        /// Gets the current runtime data for editor display.
        /// </summary>
        internal override object GetRuntimeDataEditorOnly()
        {
            if (runtimeData == null)
            {
                runtimeData = default;
            }

            return runtimeData;
        }

        /// <summary>
        /// Sets the runtime data for editor manipulation.
        /// </summary>
        internal override void SetRuntimeDataEditorOnly(object data)
        {
            runtimeData = (T)data;
        }

        /// <summary>
        /// Triggers a notification to all subscribers with the current runtime data.
        /// </summary>
        internal override void EmitEditorOnly()
        {
            TrackableEmit(false);
        }

        /// <summary>
        /// Triggers the changed subscribers using the editor previous data as the previous value and the runtime data as the current value.
        /// </summary>
        internal override void EmitChangedEditorOnly()
        {
            changedCallbacks?.Invoke(previousData, Data);
        }

        /// <summary>
        /// Triggers the before subscribers using the editor previous data as the previous value and the runtime data as the current value.
        /// </summary>
        internal override void EmitBeforeEditorOnly()
        {
            beforeCallbacks?.Invoke(previousData, Data);
        }

        /// <summary>
        /// Triggers the before subscribers, then the changed subscribers, then the subscribers, in the order they run on Set.
        /// </summary>
        internal override void EmitEverythingEditorOnly()
        {
            EmitBeforeEditorOnly();
            EmitChangedEditorOnly();
            EmitEditorOnly();
        }

        /// <summary>
        /// Gets the editor previous data used when emitting by hand.
        /// </summary>
        internal override object GetPreviousRuntimeDataEditorOnly()
        {
            return previousData;
        }

        /// <summary>
        /// Cleans the object's runtime data to its default state.
        /// </summary>
        internal override void ClearRuntimeDataEditorOnly()
        {
            runtimeData = default;
        }

        private void TrackableEmit(bool checkTracking)
        {
            if (checkTracking)
            {
                if (trackActivity)
                {
                    Printer.PrintData($"{name} - {nameof(Emit)}", Data);
                }
            }

            if (callbacks == null && beforeCallbacks == null && changedCallbacks == null)
            {
                Printer.PrintWarning(string.Format(NoSubscribersEditorMessage, name));
                return;
            }

            callbacks?.Invoke(Data);
        }
#endif
    }
}