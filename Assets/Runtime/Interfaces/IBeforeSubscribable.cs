using System;

namespace Thisaislan.Scriptables.Interfaces
{
    /// <summary>
    /// Defines methods for subscribing to and unsubscribing from a notification invoked before the data changes.
    /// </summary>
    /// <typeparam name="T">The type of data carried by the notification.</typeparam>
    public interface IBeforeSubscribable<T>
    {
        /// <summary>
        /// Registers a callback invoked before the data changes.
        /// The first parameter is the current data, the second is the incoming data.
        /// </summary>
        /// <param name="callback">The callback to register.</param>
        public void SubscribeBefore(Action<T, T> callback);

        /// <summary>
        /// Unregisters a previously subscribed callback.
        /// </summary>
        /// <param name="callback">The callback to remove.</param>
        public void UnsubscribeBefore(Action<T, T> callback);
    }
}
