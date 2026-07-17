using UnityEditor;
using UnityEngine;

namespace SandboxMicroWorld.Editor
{
    /// <summary>
    /// 辅助导入和管理 Asset Store 资源的编辑器工具
    /// </summary>
    public class AssetImportHelper
    {
        private const string MenuPath = "Tools/SandboxMicroWorld/Asset Management/";

        [MenuItem(MenuPath + "Create Character Prefabs")]
        private static void CreateCharacterPrefabs()
        {
            Debug.Log("🎨 开始创建角色预制体...");
            
            string[] characterPaths = new string[]
            {
                "Assets/Knight/Models",
                "Assets/Characters/Female/Models",
                "Assets/Peasant/Models"
            };

            foreach (string path in characterPaths)
            {
                if (AssetDatabase.IsValidFolder(path))
                {
                    Debug.Log($"✓ 找到角色模型文件夹: {path}");
                }
                else
                {
                    Debug.LogWarning($"⚠️ 未找到文件夹: {path}（等待导入完成）");
                }
            }

            Debug.Log("📝 提示：导入完成后，手动创建 Prefab 或运行 Auto-Create Prefabs");
        }

        [MenuItem(MenuPath + "Create Building Prefabs")]
        private static void CreateBuildingPrefabs()
        {
            Debug.Log("🏠 开始创建建筑预制体...");
            
            string[] buildingPaths = new string[]
            {
                "Assets/Buildings/Modular/Models",
                "Assets/Buildings/Farm/Models"
            };

            foreach (string path in buildingPaths)
            {
                if (AssetDatabase.IsValidFolder(path))
                {
                    Debug.Log($"✓ 找到建筑模型文件夹: {path}");
                }
                else
                {
                    Debug.LogWarning($"⚠️ 未找到文件夹: {path}（等待导入完成）");
                }
            }

            Debug.Log("📝 提示：导入完成后运行此命令创建建筑预制体");
        }

        [MenuItem(MenuPath + "Show Import Status")]
        private static void ShowImportStatus()
        {
            Debug.Log("=== 📊 资源导入状态检查 ===");
            
            string[] folderNames = new string[]
            {
                "Knight",
                "Characters",
                "Buildings",
                "Environments"
            };

            int importedCount = 0;
            foreach (string folder in folderNames)
            {
                string path = $"Assets/{folder}";
                if (AssetDatabase.IsValidFolder(path))
                {
                    Debug.Log($"✓ {folder} - 已导入");
                    importedCount++;
                }
                else
                {
                    Debug.Log($"✗ {folder} - 未导入");
                }
            }

            Debug.Log($"\n导入进度: {importedCount}/{folderNames.Length}");
            
            if (importedCount == folderNames.Length)
            {
                Debug.Log("✅ 所有资源已导入！可以开始创建演示场景");
            }
            else
            {
                Debug.Log("⏳ 还有资源未导入，请继续完成导入");
            }
        }

        [MenuItem(MenuPath + "Open Asset Store")]
        private static void OpenAssetStore()
        {
            Debug.Log("🌐 打开 Asset Store...");
            Application.OpenURL("https://assetstore.unity.com/");
        }

        [MenuItem(MenuPath + "Open My Assets")]
        private static void OpenMyAssets()
        {
            Debug.Log("📦 打开我的资源库...");
            Application.OpenURL("https://assetstore.unity.com/account/myassets");
        }
    }
}
