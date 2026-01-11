using UnityEngine;

namespace NikosAssets.Instantiation
{
    /// <summary>
    /// A specific default instantiator MonoBehaviour class for any Unity Object, especially useful for loading non GameObjects like Materials or AudioClips
    /// </summary>
    public class DefaultObjectInstantiationMono : BaseDefaultInstantiationMono<Object>
    {
    }
}
