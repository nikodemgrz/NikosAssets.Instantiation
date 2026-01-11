using System;
using Object = UnityEngine.Object;

namespace NikosAssets.Instantiation
{
    /// <summary>
    /// A specific data class for any Unity Object, especially useful for nonGameObjects like Materials or AudioClips
    /// </summary>
    [Serializable]
    public class InstantiationObjectData : BaseInstantiationData<Object>
    {
    }
}
