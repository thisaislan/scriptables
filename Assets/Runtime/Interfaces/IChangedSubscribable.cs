using System;

namespace Thisaislan.Scriptables.Interfaces
{
    /// <summary>
    /// Defines methods for subscribing to and unsubscribing from a notification invoked after the data changes.
    /// </summary>
    /// <typeparam name="T">The type of data carried by the notification.</typeparam>
    public interface IChangedSubscribable<T>
    {
        /// <summary>
        /// Registers a callback invoked after the data changes.
        /// The first parameter is the previous data, the second is the current data.
        /// </summary>
        /// <param name="callback">The callback to register.</param>
        public void SubscribeChanged(Action<T, T> callback);

        /// <summary>
        /// Unregisters a previously subscribed callback.
        /// </summary>
        /// <param name="callback">The callback to remove.</param>
        public void UnsubscribeChanged(Action<T, T> callback);
    }
}
