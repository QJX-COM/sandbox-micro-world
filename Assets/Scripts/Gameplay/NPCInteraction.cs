using UnityEngine;
using System.Collections.Generic;

namespace SandboxMicroWorld.Gameplay
{
    /// <summary>
    /// NPC 交互系统 - 处理与 NPC 的互动
    /// </summary>
    public class NPCInteraction : MonoBehaviour
    {
        public string npcId;
        public string npcName;
        public float interactionDistance = 2f;

        private bool isPlayerNear = false;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E) && isPlayerNear)
            {
                TriggerDialogue();
            }
        }

        private void OnTriggerEnter(Collider collision)
        {
            if (collision.CompareTag("Player"))
            {
                isPlayerNear = true;
                Debug.Log($"[NPCInteraction] 按下 E 与 {npcName} 对话");
            }
        }

        private void OnTriggerExit(Collider collision)
        {
            if (collision.CompareTag("Player"))
            {
                isPlayerNear = false;
            }
        }

        private void TriggerDialogue()
        {
            var dialogueSystem = Systems.DialogueSystem.Instance;
            if (dialogueSystem == null)
            {
                Debug.LogError("[NPCInteraction] DialogueSystem 未初始化");
                return;
            }

            var dialogues = dialogueSystem.GetDialogue(npcId);
            if (dialogues.Count == 0)
            {
                Debug.LogWarning($"[NPCInteraction] {npcName} 无对话数据");
                return;
            }

            Debug.Log($"[NPCInteraction] 开始与 {npcName} 对话");
            // TODO: 弹出对话 UI
        }
    }
}
