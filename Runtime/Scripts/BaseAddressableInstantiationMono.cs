using System.Threading;
using System.Threading.Tasks;
using NaughtyAttributes;
using NikosAssets.Helpers;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace NikosAssets.Instantiation
{
    /// <summary>
    /// An abstract wrapper class handling all the addressable logic
    /// </summary>
    /// <typeparam name="TObject">To load and cache</typeparam>
    public abstract class BaseAddressableInstantiationMono<TObject> : BaseInstantiationMono<TObject>
        where TObject : Object
    {
        /// <summary>
        /// The assetReference you want to load and cache
        /// </summary>
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public AssetReferenceT<TObject> assetReference;
        
        protected CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        public override TObject CachedAssetReference { get; set; }
        
        protected override void OnDestroy()
        {
            _cancellationTokenSource.Cancel();

            base.OnDestroy();
        }
        
        public override async Task<TObject> CreateInstanceAsync(Transform parent = null, bool worldPositionStays = false)
        {
            await LoadAssetReferenceAsync();
            return Instantiate(CachedAssetReference, parent, worldPositionStays);
        }
        
        public override async Task<TObject> CreateInstanceAsync(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            await LoadAssetReferenceAsync();
            return Instantiate(CachedAssetReference, position, rotation, parent);
        }
        
        public override async Task<TObject> LoadAssetReferenceAsync()
        {
            if (CachedAssetReference != null)
                return CachedAssetReference;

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
            
            await assetReference.LoadAssetAsync<TObject>();
            if (_cancellationTokenSource.IsCancellationRequested)
                return null;

            Object loadedAsset = assetReference.Asset;
            if (loadedAsset is TObject tObject)
                CachedAssetReference = tObject;
            else
                CachedAssetReference = ((GameObject)assetReference.Asset).GetComponentInChildren<TObject>();
            
            return CachedAssetReference;
        }
        
        public override async Task UnloadAssetReference()
        {
            await Task.CompletedTask;

            if (assetReference.Asset != null)
                assetReference.ReleaseAsset();
        }
    }
}
