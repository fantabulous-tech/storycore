using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using CoreUtils;

namespace AddressableCore.AssetBuckets {
    public abstract class BaseBucket : ScriptableObject {
        [SerializeField] private string m_BucketName;

        public string BucketName => m_BucketName.IsNullOrEmpty() ? name : m_BucketName;

        public abstract List<string> ItemNames { get; }

        public abstract bool Has(string itemName);

        public virtual void ListOut() {
            ItemNames.ForEach(Debug.Log);
        }
    }

    public abstract class GenericBucket<T> : BaseBucket where T : class {
        [SerializeField] protected T[] m_Items;

        public T[] Items => UnityUtils.GetOrSet(ref m_Items, Array.Empty<T>);

        public override bool Has(string itemName) {
            return Items.Any(item => item != null && item.ToString().Equals(itemName, StringComparison.OrdinalIgnoreCase));
        }
    }
}