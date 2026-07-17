using UnityEngine;
using System.Collections.Generic;

namespace SandboxMicroWorld.Systems
{
    /// <summary>
    /// 资源系统 - 管理玩家的资源（木材、石头、金币等）
    /// </summary>
    public class ResourceSystem : MonoBehaviour
    {
        public static ResourceSystem Instance { get; private set; }

        [System.Serializable]
        public class ResourceData
        {
            public string resourceName;
            public int amount;
        }

        private Dictionary<string, int> resources = new Dictionary<string, int>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeResources();
        }

        private void InitializeResources()
        {
            resources["wood"] = 100;
            resources["stone"] = 50;
            resources["gold"] = 0;
            resources["food"] = 20;
        }

        public int GetResource(string resourceType)
        {
            return resources.ContainsKey(resourceType) ? resources[resourceType] : 0;
        }

        public bool HasResource(string resourceType, int amount)
        {
            return GetResource(resourceType) >= amount;
        }

        public bool ConsumeResource(string resourceType, int amount)
        {
            if (HasResource(resourceType, amount))
            {
                resources[resourceType] -= amount;
                Debug.Log($"[ResourceSystem] 消耗 {amount} {resourceType}，剩余: {resources[resourceType]}");
                return true;
            }
            Debug.LogWarning($"[ResourceSystem] 资源不足！需要 {amount} {resourceType}，但只有 {GetResource(resourceType)}");
            return false;
        }

        public void AddResource(string resourceType, int amount)
        {
            if (!resources.ContainsKey(resourceType))
                resources[resourceType] = 0;
            
            resources[resourceType] += amount;
            Debug.Log($"[ResourceSystem] 获得 {amount} {resourceType}，当前: {resources[resourceType]}");
        }

        public Dictionary<string, int> GetAllResources()
        {
            return new Dictionary<string, int>(resources);
        }
    }
}
