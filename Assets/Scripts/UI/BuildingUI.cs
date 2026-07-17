using UnityEngine;
using UnityEngine.UI;

namespace SandboxMicroWorld.UI
{
    /// <summary>
    /// 建造 UI - 显示建造菜单和资源状态
    /// </summary>
    public class BuildingUI : MonoBehaviour
    {
        [SerializeField] private GameObject buildingPanel;
        [SerializeField] private Text woodText;
        [SerializeField] private Text stoneText;
        [SerializeField] private Text goldText;
        [SerializeField] private Transform buildingsContainer;
        [SerializeField] private Button buildingButtonPrefab;

        private bool isBuildingUIActive = false;

        private void Start()
        {
            if (buildingPanel != null)
                buildingPanel.SetActive(false);
        }

        private void Update()
        {
            // 按 B 打开/关闭建造菜单
            if (Input.GetKeyDown(KeyCode.B))
            {
                ToggleBuildingUI();
            }

            // 按 ESC 关闭菜单
            if (Input.GetKeyDown(KeyCode.Escape) && isBuildingUIActive)
            {
                CloseBuildingUI();
            }

            // 实时更新资源显示
            if (isBuildingUIActive)
            {
                UpdateResourceDisplay();
            }
        }

        public void ToggleBuildingUI()
        {
            if (isBuildingUIActive)
                CloseBuildingUI();
            else
                OpenBuildingUI();
        }

        private void OpenBuildingUI()
        {
            if (buildingPanel == null)
            {
                Debug.LogWarning("[BuildingUI] 建造面板未设置");
                return;
            }

            buildingPanel.SetActive(true);
            isBuildingUIActive = true;
            Cursor.lockState = CursorLockMode.None;

            UpdateResourceDisplay();
            PopulateBuildingsList();
        }

        private void CloseBuildingUI()
        {
            if (buildingPanel != null)
                buildingPanel.SetActive(false);

            isBuildingUIActive = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void UpdateResourceDisplay()
        {
            var resourceSystem = Systems.ResourceSystem.Instance;
            if (resourceSystem == null) return;

            woodText.text = $"木材: {resourceSystem.GetResource("wood")}";
            stoneText.text = $"石头: {resourceSystem.GetResource("stone")}";
            goldText.text = $"金币: {resourceSystem.GetResource("gold")}";
        }

        private void PopulateBuildingsList()
        {
            // 清除旧列表
            foreach (Transform child in buildingsContainer)
            {
                Destroy(child.gameObject);
            }

            // 创建建筑按钮（帐篷、木屋、篝火）
            string[] buildings = { "帐篷", "木屋", "篝火" };
            foreach (var building in buildings)
            {
                Button btn = Instantiate(buildingButtonPrefab, buildingsContainer);
                btn.GetComponentInChildren<Text>().text = building;
                // TODO: 添加按钮点击事件
            }
        }

        public bool IsBuildingUIActive() => isBuildingUIActive;
    }
}
