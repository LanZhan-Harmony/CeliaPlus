using System.Collections.ObjectModel;

namespace CeliaPlus.Models;

internal static class ModelCatalog
{
    internal static ObservableCollection<ModelDefinition> CreateDefault()
    {
        return
        [
            new("Celia", "小艺", "https://xiaoyi.huawei.com", "Assets/AI/Celia.png", true),
            new(
                "DeepSeek",
                "DeepSeek",
                "https://chat.deepseek.com",
                "Assets/AI/DeepSeek.png",
                true
            ),
            new(
                "Kimi",
                "Kimi",
                "https://www.kimi.com",
                "Assets/AI/Kimi-Light.png",
                true,
                "Assets/AI/Kimi-Dark.png"
            ),
            new(
                "Zai",
                "Zai",
                "https://chat.z.ai",
                "Assets/AI/Zai-Light.png",
                true,
                "Assets/AI/Zai-Dark.png"
            ),
            new("QingYan", "智谱清言", "https://chatglm.cn", "Assets/AI/QingYan.png", true),
            new("MiniMax", "MiniMax", "https://agent.minimaxi.com", "Assets/AI/MiniMax.png", true),
            new("DouBao", "豆包", "https://www.doubao.com", "Assets/AI/DouBao.png", true),
            new("Qwen", "通义千问", "https://chat.qwen.ai", "Assets/AI/Qwen.png", true),
            new(
                "Copilot",
                "Copilot",
                "https://copilot.microsoft.com",
                "Assets/AI/Copilot.png",
                false
            ),
            new(
                "ChatGPT",
                "ChatGPT",
                "https://chatgpt.com",
                "Assets/AI/ChatGPT-Light.png",
                false,
                "Assets/AI/ChatGPT-Dark.png"
            ),
            new("Gemini", "Gemini", "https://gemini.google.com", "Assets/AI/Gemini.png", false),
            new(
                "GoogleAIStudio",
                "Google AI Studio",
                "https://aistudio.google.com",
                "Assets/AI/GoogleAIStudio-Light.png",
                false,
                "Assets/AI/GoogleAIStudio-Dark.png"
            ),
            new(
                "GeminiNotebook",
                "Gemini Notebook",
                "https://notebook.google.com",
                "Assets/AI/GeminiNotebook.png",
                false
            ),
            new("Claude", "Claude", "https://claude.ai", "Assets/AI/Claude.png", false),
            new(
                "Grok",
                "Grok",
                "https://grok.com",
                "Assets/AI/Grok-Light.png",
                false,
                "Assets/AI/Grok-Dark.png"
            ),
        ];
    }
}
