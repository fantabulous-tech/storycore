using AddressableCore.AssetBuckets;
using UnityEditor;
using UnityEngine;

namespace CoreUtils.AssetBuckets {
    [CustomEditor(typeof(AddressableVOBucket))]
    public class AddressableVOBucketEditor : AddressableBucketEditor {
        protected override void OnAssetGUI(AssetListItem item) {
            GUILayout.BeginHorizontal();
            GUILayout.Label(item.Name, GUILayout.Width(AssetObjectColumnWidth));
            GUILayout.Label(item.DisplayPath);
            GUILayout.EndHorizontal();
        }
    }
}