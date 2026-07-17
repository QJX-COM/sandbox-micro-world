using UnityEngine;
using UnityEngine.UI;

namespace SandboxMicroWorld.UI
{
    /// <summary>
    /// 任务 UI - 显示当前任务进度
    /// </summary>
    public class QuestUI : MonoBehaviour
    {
        [SerializeField] private Text questTitleText;
        [SerializeField] private Text questDescriptionText;
        [SerializeField] private Text questProgressText;
        [SerializeField] private Image questMarkerImage;

        private void Update()
        {
            UpdateQuestDisplay();
        }

        private void UpdateQuestDisplay()
        {
            var questSystem = Systems.QuestSystem.Instance;
            if (questSystem == null) return;

            // 显示第一个未完成的主线任务
            var quests = questSystem.GetAllQuests();
            foreach (var quest in quests.Values)
            {
                if (!quest.isCompleted && quest.stage > 0)
                {
                    questTitleText.text = quest.title;
                    questProgressText.text = $"进度: 第 {quest.stage} 阶段";
                    return;
                }
            }

            questTitleText.text = "没有活跃任务";
            questProgressText.text = "";
        }

        public void DisplayQuestInfo(string questTitle, string questDescription)
        {
            questTitleText.text = questTitle;
            questDescriptionText.text = questDescription;
        }
    }
}
