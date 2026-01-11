using System.Threading.Tasks;
using NaughtyAttributes;
using NikosAssets.Helpers;
using UnityEngine;

namespace NikosAssets.Instantiation
{
    /// <summary>
    /// An abstract wrapper class handling the classic instantiation logic
    /// </summary>
    /// <typeparam name="TObject">To load and cache</typeparam>
    public abstract class BaseDefaultInstantiationMono<TObject> : BaseInstantiationMono<TObject>
        where TObject : Object
    {
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public TObject objToInstantiate;

        /// <summary>
        /// Just sets and returns the <see cref="objToInstantiate"/>
        /// </summary>
        public override TObject CachedAssetReference
        {
            get => objToInstantiate;
            set => objToInstantiate = value;
        }
        
        /// <summary>
        /// Just executes the default Instantiate method and returns the result
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="worldPositionStays"></param>
        /// <returns></returns>
        public override async Task<TObject> CreateInstanceAsync(Transform parent = null, bool worldPositionStays = false)
        {
            await Task.CompletedTask;
            return Instantiate(CachedAssetReference, parent, worldPositionStays);
        }
        
        /// <summary>
        /// Just executes the default Instantiate method and returns the result
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="parent"></param>
        /// <returns></returns>
        public override async Task<TObject> CreateInstanceAsync(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            await Task.CompletedTask;
            return Instantiate(CachedAssetReference, position, rotation, parent);
        }

        /// <summary>
        /// Just returns the <see cref="CachedAssetReference"/>
        /// </summary>
        /// <returns></returns>
        public override async Task<TObject> LoadAssetReferenceAsync()
        {
            await Task.CompletedTask;
            return CachedAssetReference;
        }
        
        /// <summary>
        /// For default instantiation, does nothing, as we don't unload prefabs/ original Objects
        /// </summary>
        public override async Task UnloadAssetReference()
        {
            await Task.CompletedTask;
            //we dont unload prefabs
        }
    }
}
