using UnityEngine;

namespace SandboxMicroWorld.Core
{
    /// <summary>
    /// 游戏全局配置
    /// </summary>
    public class GameConfig : MonoBehaviour
    {
        public static GameConfig Instance { get; private set; }

        [Header("Game Settings")]
        public string gameTitle = "沙盒微世界";
        public string gameVersion = "0.1.0";
        
        [Header("Player Resources")]
        public int initialWood = 100;
        public int initialStone = 50;
        public int initialGold = 0;

        [Header("Camera")]
        public float cameraDistance = 5f;
        public float cameraHeight = 2f;
        public float cameraRotationSpeed = 100f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            Debug.Log($"[GameConfig] {gameTitle} v{gameVersion} initialized");
        }
    }
}
