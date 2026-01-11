using System;
using System.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NikosAssets.Instantiation
{
    /// <summary>
    /// Defines a contract for instantiating Unity Objects in an async manner.
    /// </summary>
    /// <typeparam name="TObject">
    /// The type of the Unity object managed by this interface, constrained to UnityEngine.Object types.
    /// </typeparam>
    public interface IInstantiation<TObject> : IDisposable
        where TObject : Object
    {
        /// <summary>
        /// Either set a cached asset yourself or call and await <see cref="LoadAssetReferenceAsync()"/> to initialize this property.
        /// By default, this cached asset reference will be used for Instantiation and it is even recommended you use it yourself to avoid overhead.
        /// </summary>
        public TObject CachedAssetReference { get; set; }
        
        public Task<TObject> CreateInstanceAsync(Transform parent = null, bool worldPositionStays = false);

        public Task<TObject> CreateInstanceAsync(Vector3 position, Quaternion rotation, Transform parent = null);
        
        /// <summary>
        /// Loads the Object to clone and caches it in the <see cref="CachedAssetReference"/>
        /// </summary>
        /// <returns>
        /// The <see cref="CachedAssetReference"/>
        /// </returns>
        public Task<TObject> LoadAssetReferenceAsync();
        
        /// <summary>
        /// Unloads the <see cref="CachedAssetReference"/> when using addressables.
        /// For convenience you can also just call <see cref="Dispose()"/>.
        /// </summary>
        /// <returns></returns>
        public Task UnloadAssetReference();
    }
}
