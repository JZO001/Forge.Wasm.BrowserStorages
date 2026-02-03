using Forge.Wasm.BrowserStorages.Serialization.LocalStorage;
using Forge.Wasm.BrowserStorages.Services.Abstraction;
using Forge.Wasm.BrowserStorages.Storage.LocalStorage;
using Microsoft.Extensions.Logging;

namespace Forge.Wasm.BrowserStorages.Services.LocalStorage
{

    /// <summary>LocalStorage service with asynhronous methods</summary>
    public class LocalStorageServiceAsync : StorageServiceBaseAsync, ILocalStorageServiceAsync
    {

        /// <summary>Initializes a new instance of the <see cref="LocalStorageServiceAsync" /> class.</summary>
        /// <param name="logger">The logger.</param>
        /// <param name="storageProvider">The storage provider.</param>
        /// <param name="serializationProvider">The serialization provider.</param>
        public LocalStorageServiceAsync(ILogger<LocalStorageServiceAsync> logger,
            ILocalStorageProviderAsync storageProvider,
            ISerializationProvider serializationProvider) :
            base(logger, storageProvider, serializationProvider)
        {
            logger.LogDebug("{TypeName}.ctor, ILocalStorageProviderAsync, hash: {HashCode}", GetType().Name, storageProvider.GetHashCode());
            logger.LogDebug("{TypeName}.ctor, ISerializationProvider, hash: {HashCode}", GetType().Name, serializationProvider.GetHashCode());
        }

    }

}
