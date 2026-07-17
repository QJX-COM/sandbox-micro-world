using UnityEngine;
using System.Collections.Generic;

namespace SandboxMicroWorld.Systems
{
    /// <summary>
    /// 任务系统 - 管理主线任务进度
    /// </summary>
    public class QuestSystem : MonoBehaviour
    {
        public static QuestSystem Instance { get; private set; }

        [System.Serializable]
        public class Quest
        {
            public string questId;
            public string title;
            public int stage; // 当前阶段 (0=未开始, 1=进行中, 2=已完成)
            public bool isCompleted;
        }

        private Dictionary<string, Quest> quests = new Dictionary<string, Quest>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeQuests();
        }

        private void InitializeQuests()
        {
            // Phase 1 的 3 个主线任务
            quests["q001_enter_town"] = new Quest
            {
                questId = "q001_enter_town",
                title = "进入边缘镇",
                stage = 1, // 开始时进行中
                isCompleted = false
            };

            quests["q002_get_land"] = new Quest
            {
                questId = "q002_get_land",
                title = "获得你的土地",
                stage = 0, // 开始时未开始
                isCompleted = false
            };

            quests["q003_build_house"] = new Quest
            {
                questId = "q003_build_house",
                title = "建造你的第一间房",
                stage = 0, // 开始时未开始
                isCompleted = false
            };
        }

        public Quest GetQuest(string questId)
        {
            return quests.ContainsKey(questId) ? quests[questId] : null;
        }

        public bool IsQuestCompleted(string questId)
        {
            return quests.ContainsKey(questId) && quests[questId].isCompleted;
        }

        public void CompleteQuest(string questId)
        {
            if (quests.ContainsKey(questId))
            {
                quests[questId].isCompleted = true;
                quests[questId].stage = 2;
                Debug.Log($"[QuestSystem] 任务完成: {questId}");
            }
        }

        public void AdvanceQuestStage(string questId)
        {
            if (quests.ContainsKey(questId))
            {
                quests[questId].stage++;
                Debug.Log($"[QuestSystem] 任务进度: {questId} 现在在第 {quests[questId].stage} 阶段");
            }
        }

        public Dictionary<string, Quest> GetAllQuests()
        {
            return new Dictionary<string, Quest>(quests);
        }
    }
}
