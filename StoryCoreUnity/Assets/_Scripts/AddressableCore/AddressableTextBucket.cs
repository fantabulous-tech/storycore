using System.IO;
using UnityEditor;
using UnityEngine;

namespace AddressableCore.AssetBuckets {
    [CreateAssetMenu(menuName = "Addressables/Bucket/Text Asset Bucket")]
    public class AddressableTextBucket : GenericAddressableBucket<TextAsset> {
#if UNITY_EDITOR
        public override bool EDITOR_CanAdd(Object asset) {
            return asset && !Directory.Exists(AssetDatabase.GetAssetPath(asset)) && base.EDITOR_CanAdd(asset);
        }
#endif
    }
}
