using System;

namespace Forge.Wasm.BrowserStorages.Services
{

    /// <summary>Represents the data changing event args, after it changed</summary>
    [Serializable]
    public class AfterChangeEventArgs : EventArgs
    {
        /// <summary>Initializes a new instance of the <see cref="AfterChangeEventArgs"/> class.</summary>
        public AfterChangeEventArgs(string key, object previousValue, object newValue)
        {
            Key = key;
            PreviousValue = previousValue;
            NewValue = newValue;
        }

        /// <summary>Gets the key.</summary>
        /// <value>The key.</value>
        public string Key { get; }

        /// <summary>Gets the previous value.</summary>
        /// <value>The previous value.</value>
        public object PreviousValue { get; }

        /// <summary>The new value.</summary>
        /// <value>The new value.</value>
        public object NewValue { get; }

    }

}