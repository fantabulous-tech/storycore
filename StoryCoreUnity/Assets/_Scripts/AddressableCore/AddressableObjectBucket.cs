using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace AddressableCore.AssetBuckets {
    [CreateAssetMenu(menuName = "Addressables/Bucket/Generic Object Bucket")]
    public class AddressableObjectBucket : GenericAddressableBucket<Object> {
#if UNITY_EDITOR
        public override bool EDITOR_CanAdd(Object asset) {
            return asset && !Directory.Exists(AssetDatabase.GetAssetPath(asset)) && base.EDITOR_CanAdd(asset);
        }
#endif
    }
}
