using UnityEngine;
using System.Collections.Generic;

namespace SandboxMicroWorld.Systems
{
    /// <summary>
    /// 建造系统 - 允许玩家在其领地上建造建筑
    /// </summary>
    public class BuildingSystem : MonoBehaviour
    {
        public static BuildingSystem Instance { get; private set; }

        [System.Serializable]
        public class BuildingData
        {
            public string buildingId;
            public string buildingName;
            public Vector3 position;
            public int buildingState; // 0=规划, 1=建造中, 2=完成
        }

        private List<BuildingData> placedBuildings = new List<BuildingData>();
        private LayerMask buildingLayer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                OpenBuildingMenu();
            }
        }

        private void OpenBuildingMenu()
        {
            Debug.Log("[BuildingSystem] 打开建造菜单");
            // TODO: 显示建造 UI
        }

        public bool TryPlaceBuilding(string buildingId, Vector3 position)
        {
            var resourceSystem = ResourceSystem.Instance;
            if (resourceSystem == null)
            {
                Debug.LogError("[BuildingSystem] ResourceSystem 未初始化");
                return false;
            }

            // 检查资源（这里需要从 buildings.json 读取成本）
            int woodCost = 20;
            int stoneCost = 10;

            if (!resourceSystem.HasResource("wood", woodCost) || !resourceSystem.HasResource("stone", stoneCost))
            {
                Debug.LogWarning("[BuildingSystem] 资源不足，无法建造");
                return false;
            }

            // 消耗资源
            resourceSystem.ConsumeResource("wood", woodCost);
            resourceSystem.ConsumeResource("stone", stoneCost);

            // 创建建筑记录
            var building = new BuildingData
            {
                buildingId = buildingId,
                buildingName = buildingId,
                position = position,
                buildingState = 2 // 直接完成（Phase 1 不需要建造过程）
            };

            placedBuildings.Add(building);
            Debug.Log($"[BuildingSystem] 建造了 {buildingId} 在 {position}");

            return true;
        }

        public List<BuildingData> GetPlacedBuildings()
        {
            return new List<BuildingData>(placedBuildings);
        }
    }
}
