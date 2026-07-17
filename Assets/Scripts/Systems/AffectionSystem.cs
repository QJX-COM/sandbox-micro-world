using UnityEngine;
using System.Collections.Generic;

namespace SandboxMicroWorld.Systems
{
    /// <summary>
    /// 好感度系统 - 追踪 NPC 好感度
    /// </summary>
    public class AffectionSystem : MonoBehaviour
    {
        public static AffectionSystem Instance { get; private set; }

        private Dictionary<string, int> affectionValues = new Dictionary<string, int>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAffection();
        }

        private void InitializeAffection()
        {
            affectionValues["hermann"] = 0;
            affectionValues["edmund"] = 0;
            affectionValues["harold"] = 0;
        }

        public int GetAffection(string npcId)
        {
            return affectionValues.ContainsKey(npcId) ? affectionValues[npcId] : 0;
        }

        public void AddAffection(string npcId, int amount)
        {
            if (affectionValues.ContainsKey(npcId))
            {
                affectionValues[npcId] = Mathf.Clamp(affectionValues[npcId] + amount, -100, 100);
                Debug.Log($"[AffectionSystem] {npcId} 好感度变化 {amount:+0;-0;0}, 当前: {affectionValues[npcId]}");
            }
        }

        public bool HasPositiveAffection(string npcId)
        {
            return GetAffection(npcId) > 0;
        }

        public int GetHearts(string npcId)
        {
            int affection = GetAffection(npcId);
            return Mathf.Max(0, affection / 20); // 每 20 点好感度 = 1 颗心
        }
    }
}
