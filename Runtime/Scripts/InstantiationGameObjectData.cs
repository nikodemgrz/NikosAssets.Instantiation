using System;
using UnityEngine;

namespace NikosAssets.Instantiation
{
    /// <summary>
    /// A specific data class for any Unity GameObject (gameObject reference, a prefab or an assetReference)
    /// </summary>
    [Serializable]
    public class InstantiationGameObjectData : BaseInstantiationData<GameObject>
    {
    }
}
