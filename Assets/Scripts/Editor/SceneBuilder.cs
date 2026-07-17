using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace SandboxMicroWorld.Editor
{
    /// <summary>
    /// 自动化场景构建工具 - 快速创建第一个可玩的场景
    /// 使用方式：在 Unity 编辑器菜单中 Tools → Build Demo Scene
    /// </summary>
    public class SceneBuilder
    {
        [MenuItem("Tools/SandboxMicroWorld/Build Demo Scene")]
        public static void BuildDemoScene()
        {
            Debug.Log("[SceneBuilder] 开始构建演示场景...");

            // 创建新场景
            Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            
            // 设置场景名称
            EditorSceneManager.SaveScene(newScene, "Assets/Scenes/MainScene.unity");

            // 获取默认的 Main Camera 和 Directional Light
            GameObject mainCamera = GameObject.Find("Main Camera");
            Light directionalLight = FindObjectOfType<Light>();

            // 设置摄像机
            if (mainCamera != null)
            {
                mainCamera.name = "MainCamera";
                mainCamera.transform.position = new Vector3(0, 2, -5);
                mainCamera.GetComponent<Camera>().fieldOfView = 60;
            }

            // 设置光线
            if (directionalLight != null)
            {
                directionalLight.transform.rotation = Quaternion.Euler(50, -30, 0);
                directionalLight.intensity = 1.2f;
            }

            // 创建地面
            CreateGround();

            // 创建 GameManager（包含所有系统）
            CreateGameManager();

            // 创建玩家
            CreatePlayer();

            // 创建 NPC（用 Cube 占位符）
            CreateNPC("Hermann", new Vector3(5, 0, 5), "hermann", "酒馆老板");
            CreateNPC("Edmund", new Vector3(15, 0, 10), "edmund", "镇长");
            CreateNPC("Harold", new Vector3(10, 0, 15), "harold", "铁匠");

            // 创建建筑占位符
            CreateBuildingPlaceholder("Tavern", new Vector3(5, 0, 20), "酒馆");
            CreateBuildingPlaceholder("TownHall", new Vector3(20, 0, 20), "镇长府邸");

            // 创建玩家领地标记
            CreatePlayerLand();

            Debug.Log("[SceneBuilder] ✅ 演示场景构建完成！");
            Debug.Log("[SceneBuilder] 提示：");
            Debug.Log("  - 地面：绿色平面");
            Debug.Log("  - NPC：蓝色立方体（靠近按 E 交互）");
            Debug.Log("  - 建筑：红色立方体");
            Debug.Log("  - 玩家领地：黄色框线区域");
            Debug.Log("  - 按下 Play 按钮开始测试！");
        }

        private static void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.scale = new Vector3(50, 1, 50);
            ground.transform.position = new Vector3(0, -0.5f, 0);

            // 设置材质颜色（绿色）
            Material groundMat = new Material(Shader.Find("Standard"));
            groundMat.color = new Color(0.2f, 0.8f, 0.2f, 1f);
            ground.GetComponent<Renderer>().material = groundMat;

            // 删除碰撞体的刚体组件（Plane 不需要）
            Object.DestroyImmediate(ground.GetComponent<Rigidbody>());
        }

        private static void CreateGameManager()
        {
            GameObject gameManager = new GameObject("GameManager");
            gameManager.transform.position = Vector3.zero;

            // 添加所有系统脚本
            gameManager.AddComponent<Core.GameConfig>();
            gameManager.AddComponent<Systems.DialogueSystem>();
            gameManager.AddComponent<Systems.AffectionSystem>();
            gameManager.AddComponent<Systems.ResourceSystem>();
            gameManager.AddComponent<Systems.BuildingSystem>();
            gameManager.AddComponent<Systems.QuestSystem>();

            Debug.Log("[SceneBuilder] ✓ GameManager 已创建，包含所有系统");
        }

        private static void CreatePlayer()
        {
            // 创建玩家主体
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0, 0, 0);

            // 添加 CharacterController
            CharacterController charController = player.AddComponent<CharacterController>();
            charController.height = 2f;
            charController.radius = 0.5f;

            // 添加 PlayerController 脚本
            Gameplay.PlayerController playerController = player.AddComponent<Gameplay.PlayerController>();
            playerController.moveSpeed = 5f;
            playerController.rotationSpeed = 10f;
            playerController.characterController = charController;

            // 创建玩家模型（蓝色立方体）
            GameObject playerModel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            playerModel.name = "Model";
            playerModel.transform.parent = player.transform;
            playerModel.transform.localPosition = Vector3.zero;
            playerModel.transform.localScale = new Vector3(0.8f, 1.5f, 0.8f);

            // 设置模型材质（蓝色）
            Material playerMat = new Material(Shader.Find("Standard"));
            playerMat.color = new Color(0.2f, 0.5f, 1f, 1f);
            playerModel.GetComponent<Renderer>().material = playerMat;

            // 删除碰撞体的刚体（使用 CharacterController 控制）
            Object.DestroyImmediate(playerModel.GetComponent<Rigidbody>());

            // 创建相机目标点
            GameObject cameraTarget = new GameObject("CameraTarget");
            cameraTarget.transform.parent = player.transform;
            cameraTarget.transform.localPosition = new Vector3(0, 1f, 0);

            // 把 Main Camera 移到 CameraTarget 下
            GameObject mainCamera = GameObject.Find("Main Camera");
            if (mainCamera != null)
            {
                mainCamera.transform.parent = cameraTarget.transform;
                mainCamera.transform.localPosition = new Vector3(0, 0, 3);
                mainCamera.transform.localRotation = Quaternion.identity;
                playerController.mainCamera = mainCamera.GetComponent<Camera>();
            }

            Debug.Log("[SceneBuilder] ✓ 玩家已创建（蓝色立方体）");
        }

        private static void CreateNPC(string npcName, Vector3 position, string npcId, string displayName)
        {
            GameObject npc = new GameObject(npcName);
            npc.transform.position = position;

            // 创建 NPC 模型（蓝色立方体）
            GameObject npcModel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            npcModel.name = "Model";
            npcModel.transform.parent = npc.transform;
            npcModel.transform.localPosition = Vector3.zero;
            npcModel.transform.localScale = new Vector3(0.7f, 1.5f, 0.7f);

            // 设置模型材质（蓝色）
            Material npcMat = new Material(Shader.Find("Standard"));
            npcMat.color = new Color(0.3f, 0.6f, 1f, 1f);
            npcModel.GetComponent<Renderer>().material = npcMat;

            // 删除刚体
            Object.DestroyImmediate(npcModel.GetComponent<Rigidbody>());

            // 添加 Sphere Collider 作为交互区域
            SphereCollider interactionCollider = npc.AddComponent<SphereCollider>();
            interactionCollider.radius = 2f;
            interactionCollider.isTrigger = true;

            // 添加 NPCInteraction 脚本
            Gameplay.NPCInteraction interaction = npc.AddComponent<Gameplay.NPCInteraction>();
            interaction.npcId = npcId;
            interaction.npcName = displayName;
            interaction.interactionDistance = 2f;

            // 添加标签
            npc.tag = "NPC";

            Debug.Log($"[SceneBuilder] ✓ NPC '{displayName}' 已创建");
        }

        private static void CreateBuildingPlaceholder(string buildingName, Vector3 position, string displayName)
        {
            GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = buildingName;
            building.transform.position = position;
            building.transform.localScale = new Vector3(3, 2, 3);

            // 设置材质（红色）
            Material buildingMat = new Material(Shader.Find("Standard"));
            buildingMat.color = new Color(0.8f, 0.2f, 0.2f, 0.7f);
            building.GetComponent<Renderer>().material = buildingMat;

            // 删除刚体
            Object.DestroyImmediate(building.GetComponent<Rigidbody>());

            // 添加标签
            building.tag = "Building";

            Debug.Log($"[SceneBuilder] ✓ 建筑 '{displayName}' 已创建");
        }

        private static void CreatePlayerLand()
        {
            // 创建玩家领地的可视化框
            GameObject playerLand = new GameObject("PlayerLand");
            playerLand.transform.position = new Vector3(30, 0, 0);

            // 用 4 个立方体绘制边界框（黄色）
            Vector3 landCenter = new Vector3(30, 0, 0);
            float landSize = 20;

            Material landMat = new Material(Shader.Find("Standard"));
            landMat.color = new Color(1f, 1f, 0.2f, 0.5f);

            // 四个角
            Vector3[] corners = new Vector3[]
            {
                landCenter + new Vector3(landSize, 0, landSize),
                landCenter + new Vector3(landSize, 0, -landSize),
                landCenter + new Vector3(-landSize, 0, -landSize),
                landCenter + new Vector3(-landSize, 0, landSize)
            };

            for (int i = 0; i < 4; i++)
            {
                GameObject corner = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                corner.name = $"Corner_{i}";
                corner.transform.parent = playerLand.transform;
                corner.transform.position = corners[i];
                corner.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                corner.GetComponent<Renderer>().material = landMat;
                Object.DestroyImmediate(corner.GetComponent<Rigidbody>());
            }

            Debug.Log("[SceneBuilder] ✓ 玩家领地标记已创建（黄色角标）");
        }
    }
}
