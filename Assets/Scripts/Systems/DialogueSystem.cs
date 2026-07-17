using UnityEngine;
using System.Collections.Generic;

namespace SandboxMicroWorld.Systems
{
    /// <summary>
    /// 对话系统 - 管理 NPC 对话和选项
    /// </summary>
    public class DialogueSystem : MonoBehaviour
    {
        public static DialogueSystem Instance { get; private set; }

        [System.Serializable]
        public class DialogueNode
        {
            public string npcName;
            public string text;
            public List<DialogueChoice> choices = new List<DialogueChoice>();
        }

        [System.Serializable]
        public class DialogueChoice
        {
            public string text;
            public int affectionChange;
            public int nextNodeId;
        }

        private Dictionary<string, List<DialogueNode>> dialogues = new Dictionary<string, List<DialogueNode>>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDialogues();
        }

        private void InitializeDialogues()
        {
            // 赫尔曼的对话
            dialogues["hermann"] = new List<DialogueNode>
            {
                new DialogueNode
                {
                    npcName = "赫尔曼",
                    text = "欢迎来到边缘镇！我是这家酒馆的老板。你看起来像是个冒险者。",
                    choices = new List<DialogueChoice>
                    {
                        new DialogueChoice { text = "请告诉我更多关于这个镇子的信息。", affectionChange = 10, nextNodeId = 0 },
                        new DialogueChoice { text = "给我来杯酒。", affectionChange = 5, nextNodeId = 0 }
                    }
                }
            };

            // 埃德蒙的对话
            dialogues["edmund"] = new List<DialogueNode>
            {
                new DialogueNode
                {
                    npcName = "埃德蒙",
                    text = "欢迎！我是这个镇子的镇长。我们一直在寻找像你这样的冒险家来帮助我们。",
                    choices = new List<DialogueChoice>
                    {
                        new DialogueChoice { text = "我可以做什么来帮助？", affectionChange = 15, nextNodeId = 0 },
                        new DialogueChoice { text = "这里需要什么吗？", affectionChange = 5, nextNodeId = 0 }
                    }
                }
            };

            // 哈罗德的对话
            dialogues["harold"] = new List<DialogueNode>
            {
                new DialogueNode
                {
                    npcName = "哈罗德",
                    text = "嗯？又来一个客人。我是哈罗德，这个镇子的铁匠。需要什么吗？",
                    choices = new List<DialogueChoice>
                    {
                        new DialogueChoice { text = "你可以修理我的工具吗？", affectionChange = 10, nextNodeId = 0 },
                        new DialogueChoice { text = "只是随便看看。", affectionChange = 0, nextNodeId = 0 }
                    }
                }
            };
        }

        public List<DialogueNode> GetDialogue(string npcId)
        {
            if (dialogues.TryGetValue(npcId, out var dialogue))
                return dialogue;
            return new List<DialogueNode>();
        }
    }
}
