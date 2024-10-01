using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace AddressableCore.AssetBuckets {
    [CreateAssetMenu(menuName = "Addressables/Bucket/Prefab Bucket")]
    public class AddressablePrefabBucket : GenericAddressableBucket<GameObject> {
#if UNITY_EDITOR
        public override bool EDITOR_CanAdd(Object asset) {
            if (!asset) {
                return false;
            }

            PrefabAssetType prefabType = PrefabUtility.GetPrefabAssetType(asset);
            bool rightType = prefabType == PrefabAssetType.Regular || prefabType == PrefabAssetType.Variant;
            return rightType && base.EDITOR_CanAdd(asset);
        }
#endif
    }
}
