using System.Threading;
using System.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;

namespace NikosAssets.Instantiation
{
    /// <summary>
    /// A wrapper class to handle the instantiation implementation as a serializable object
    /// that can be configured as a field in the Unity inspector
    /// </summary>
    /// <typeparam name="TObject"></typeparam>
    public abstract class BaseInstantiationData<TObject> : IInstantiation<TObject>
        where TObject : Object
    {
        /// <summary>
        /// set to true if you want to assign an assetReference and load it
        /// </summary>
        [Tooltip("set to true if you want to assign an assetReference and load it")]
        public bool loadAssetReference;
        
        [ShowIf(nameof(loadAssetReference))] [AllowNesting]
        public AssetReference assetReference;
        
        [FormerlySerializedAs("gameObjectReference")]
        [HideIf(nameof(loadAssetReference))]
        [AllowNesting]
        public TObject objectReference;
        
        protected CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        public TObject CachedAssetReference { get; set; }

        public void Dispose()
        {
            _cancellationTokenSource.Cancel();

            UnloadAssetReference().WrapErrors();
        }
        
        public async Task<TObject> CreateInstanceAsync(Transform parent = null, bool worldPositionStays = false)
        {
            if (loadAssetReference)
                await LoadAssetReferenceAsync();
            
            return Object.Instantiate(CachedAssetReference, parent);
        }
        
        public async Task<TObject> CreateInstanceAsync(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (loadAssetReference)
                await LoadAssetReferenceAsync();
            
            return Object.Instantiate(CachedAssetReference, position, rotation, parent);
        }
        
        public async Task<TObject> LoadAssetReferenceAsync()
        {
            if (CachedAssetReference != null)
                return CachedAssetReference;
            
            if (!loadAssetReference)
            {
                if (CachedAssetReference == null)
                    CachedAssetReference = objectReference;
                
                return CachedAssetReference;
            }

            var handle = assetReference.OperationHandle;
            if (handle.IsValid())
            {
                await handle;
                if (_cancellationTokenSource.IsCancellationRequested)
                    return null;
                
                object loadedHandleResult = handle.Result;
                if (loadedHandleResult is TObject tHandleObject)
                    CachedAssetReference = tHandleObject;
                else
                    CachedAssetReference = ((GameObject)loadedHandleResult).GetComponentInChildren<TObject>();
                
                return CachedAssetReference;
            }
            
            await assetReference.LoadAssetAsync<Object>();
            if (_cancellationTokenSource.IsCancellationRequested)
                return null;

            Object loadedAsset = assetReference.Asset;
            if (loadedAsset is TObject tObject)
                CachedAssetReference = tObject;
            else
                CachedAssetReference = ((GameObject)assetReference.Asset).GetComponentInChildren<TObject>();
            
            return CachedAssetReference;
        }
        
        public async Task UnloadAssetReference()
        {
            if (!loadAssetReference)
                return;
            
            await Task.CompletedTask;
            
            if (assetReference != null
                && assetReference.IsValid()
                && assetReference.Asset != null)
            {
                assetReference.ReleaseAsset();
            }
        }
    }
}
