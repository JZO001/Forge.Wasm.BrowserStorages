using Forge.Wasm.BrowserStorages.Serialization.Abstraction;
using Microsoft.Extensions.Options;
using System;
using System.Text.Json;

namespace Forge.Wasm.BrowserStorages.Serialization.DefaultSerializer.Abstraction
{

    /// <summary>Built-in .NET Json serializer</summary>
    public abstract class JsonSerializerBase<TOptions> : ISerializationProviderBase where TOptions : SerializerOptionsBase, new()
    {

        private readonly TOptions _options;

        /// <summary>Initializes a new instance of the <see cref="JsonSerializerBase{TOptions}" /> class.</summary>
        /// <param name="options">The options.</param>
        /// <exception cref="System.ArgumentNullException">options</exception>
        protected JsonSerializerBase(IOptions<TOptions> options)
        {
            if (options is null) throw new ArgumentNullException(nameof(options));
            _options = options.Value;
        }

        /// <summary>Initializes a new instance of the <see cref="JsonSerializerBase{TOptions}" /> class.</summary>
        /// <param name="sessionStorageOptions">The session storage options.</param>
        protected JsonSerializerBase(TOptions sessionStorageOptions)
        {
            if (sessionStorageOptions is null) throw new ArgumentNullException(nameof(sessionStorageOptions));
            _options = sessionStorageOptions;
        }

        /// <summary>Serializes the specified object.</summary>
        /// <typeparam name="TData">Type of the object</typeparam>
        /// <param name="data">The object.</param>
        /// <returns>Object represented by a string</returns>
        public string Serialize<TData>(TData data)
        {
            return JsonSerializer.Serialize(data, _options.SerializeOptions);
        }

        /// <summary>Deserializes the specified text.</summary>
        /// <typeparam name="TData"></typeparam>
        /// <param name="text">The text.</param>
        /// <returns>The object or value</returns>
        public TData Deserialize<TData>(string text)
        {
            return JsonSerializer.Deserialize<TData>(text, _options.DeserializeOptions);
        }

    }

}
