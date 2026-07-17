using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace SandboxMicroWorld.UI
{
    /// <summary>
    /// 对话 UI - 显示 NPC 对话和选项
    /// </summary>
    public class DialogueUI : MonoBehaviour
    {
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Text npcNameText;
        [SerializeField] private Text dialogueText;
        [SerializeField] private Transform choicesContainer;
        [SerializeField] private Button choiceButtonPrefab;

        private bool isDialogueActive = false;

        private void Start()
        {
            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && isDialogueActive)
            {
                CloseDialogue();
            }
        }

        /// <summary>
        /// 显示对话
        /// </summary>
        public void ShowDialogue(string npcName, string dialogueText, List<(string text, int affectionChange)> choices)
        {
            if (dialoguePanel == null)
            {
                Debug.LogWarning("[DialogueUI] 对话面板未设置");
                return;
            }

            npcNameText.text = npcName;
            this.dialogueText.text = dialogueText;

            // 清除旧选项
            foreach (Transform child in choicesContainer)
            {
                Destroy(child.gameObject);
            }

            // 创建选项按钮
            foreach (var choice in choices)
            {
                Button choiceButton = Instantiate(choiceButtonPrefab, choicesContainer);
                choiceButton.GetComponentInChildren<Text>().text = choice.text;
                // TODO: 添加按钮点击事件处理
            }

            dialoguePanel.SetActive(true);
            isDialogueActive = true;
            Cursor.lockState = CursorLockMode.None; // 解锁鼠标
        }

        public void CloseDialogue()
        {
            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);

            isDialogueActive = false;
            Cursor.lockState = CursorLockMode.Locked; // 锁定鼠标
        }

        public bool IsDialogueActive() => isDialogueActive;
    }
}
