using System.Threading.Tasks;
using NikosAssets.Helpers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NikosAssets.Instantiation
{
    /// <summary>
    /// A wrapper class to handle the instantiation implementation as a MonoBehaviour
    /// </summary>
    /// <typeparam name="TObject"></typeparam>
    public abstract class BaseInstantiationMono<TObject> : BaseNotesMono, IInstantiation<TObject>
        where TObject : Object
    {
        /// <summary>
        /// Calls <see cref="Dispose"/>
        /// </summary>
        protected virtual void OnDestroy()
        {
            Dispose();
        }

        /// <summary>
        /// Executed by <see cref="OnDestroy"/>
        /// </summary>
        public virtual void Dispose()
        {
            UnloadAssetReference().WrapErrors();
        }
        
        public abstract TObject CachedAssetReference { get; set; }
        
        public abstract Task<TObject> CreateInstanceAsync(Transform parent = null, bool worldPositionStays = false);
        
        public abstract Task<TObject> CreateInstanceAsync(Vector3 position, Quaternion rotation,
            Transform parent = null);
        
        public abstract Task<TObject> LoadAssetReferenceAsync();
        public abstract Task UnloadAssetReference();
    }
}
