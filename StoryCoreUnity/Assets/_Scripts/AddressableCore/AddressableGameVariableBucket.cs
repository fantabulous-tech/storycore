using CoreUtils.GameVariables;
using UnityEngine;

namespace AddressableCore.AssetBuckets {
    [CreateAssetMenu(fileName = "Game Variable Bucket", menuName = "Addressables/Bucket/Game Variable Bucket")]
    public class AddressableGameVariableBucket : GenericAddressableBucket<BaseGameVariable> { }
}