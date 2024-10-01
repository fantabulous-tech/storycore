using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace CoreUtils.AssetBuckets {

    public abstract class GenericAssetBucket<T> : BaseAssetBucket where T : Object {
        public override Type AssetType => typeof(T);
        public override Type AssetSearchType => typeof(T);

        public T[] Items {
            get {
                try {
                    return AssetRefs.Select(a => a.Asset).Cast<T>().ToArray();
                }
                catch (Exception e) {
                    Debug.LogException(e, this);
                    throw;
                }
            }
        }

        public virtual T Get(string assetName) {
            return (T)AssetRefs.FirstOrDefault(a => a != null && a.Name.Equals(assetName, StringComparison.OrdinalIgnoreCase))?.Asset;
        }

        protected virtual string GetName(T asset) {
            return asset.name;
        }

#if UNITY_EDITOR
        public override void EDITOR_Clear() {
            AssetRefs.Clear();
        }

        public override bool EDITOR_IsMissing(string path) {
            // If this is an invalid path, then this path isn't missing.
            if (!EDITOR_IsValidDirectory(path)) {
                return false;
            }

            // If the guid already exists, then this path isn't missing.
            string guid = AssetDatabase.AssetPathToGUID(path);
            if (AssetRefs.Any(r => r.Guid != null && r.Guid.Equals(guid))) {
                return false;
            }

            // We now have a valid path and a missing guid, so we should load and test the asset itself.
            // If we can add the asset, then this path is missing.
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            return EDITOR_CanAdd(asset);
        }

        public override string EDITOR_GetAssetName(Object asset) {
            return asset && asset is T typedAsset ? GetName(typedAsset) : $"None ({AssetType.Name})";
        }

        private T EDITOR_GetTypedAsset(Object asset) {
            GameObject go = asset as GameObject;

            T typedAsset;

            if (go != null && typeof(Component).IsAssignableFrom(typeof(T))) {
                // Only get the component if the type is a Component.
                typedAsset = go.GetComponent<T>();
            } else {
                // Otherwise case to the desired type (even when it's a GameObject)
                typedAsset = asset as T;
            }

            return typedAsset;
        }

        public override bool EDITOR_CanAdd(Object asset) {
            return EDITOR_GetTypedAsset(asset);
        }

        public override void EDITOR_TryAdd(Object asset) {
            T typedAsset = EDITOR_GetTypedAsset(asset);

            if (typedAsset && AssetRefs.All(a => a.Asset != typedAsset)) {
                string path = AssetDatabase.GetAssetPath(asset);
                string guid = AssetDatabase.AssetPathToGUID(path);
                AssetRefs.Add(new AssetReference(typedAsset, EDITOR_GetAssetName(typedAsset), guid));
            }
        }

        public override void EDITOR_ForceAdd(HashSet<Object> newObjects) {
            foreach (Object asset in newObjects) {
                string path = AssetDatabase.GetAssetPath(asset);
                string guid = AssetDatabase.AssetPathToGUID(path);
                AssetRefs.Add(new AssetReference(asset, EDITOR_GetAssetName(asset), guid));
            }
        }

        public override void EDITOR_Sort(Comparison<Object> comparer) {
            AssetRefs.Sort((a1, a2) => comparer.Invoke(a1.Asset, a2.Asset));
            EDITOR_RaiseUpdated();
        }
#endif
    }

    [Serializable]
    public class AssetReference {
        public string Name;
        public string Guid;
        public Object Asset;

        public AssetReference(Object asset, string name, string guid) {
            Asset = asset;
            Name = name.ToLower();
            Guid = guid;
        }
    }
}
