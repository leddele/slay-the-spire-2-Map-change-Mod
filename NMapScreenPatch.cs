using HarmonyLib;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using System;

namespace MyMapMod.Patches;

[HarmonyPatch(typeof(NMapScreen), "_Ready")]
public static class NMapScreenReadyPatch
{
    public static void Postfix(NMapScreen __instance)
    {
        // 1. 获取图例容器
        var legend = __instance.GetNodeOrNull<Control>("MapLegend");
        if (legend == null || legend.HasNode("MapModUI")) return;

        // 2. 创建 UI 容器
        VBoxContainer menu = new VBoxContainer();
        menu.Name = "MapModUI";
        
        // --- 【核心修改：位置调整】 ---
        legend.AddChild(menu);
        legend.MoveChild(menu, 0); // 确保在图例列表的最上方
        
        // 调整坐标。数值越负，按钮越靠上。
        // 如果 -300 还是不够高，可以尝试 -400 或 -500。
        menu.Position = new Vector2(0, -200); 
        
        // 确保容器宽度足够，防止按钮文字换行
        menu.CustomMinimumSize = new Vector2(220, 0);

        // --- 添加功能按钮 ---
        AddLabel(menu, "--- 地图控制器 ---");
        AddBtn(menu, "切换：森林 (Act 1A)", () => MapSwitcher.SwitchActVariant("1A"));
        AddBtn(menu, "切换：潜港 (Act 1B)", () => MapSwitcher.SwitchActVariant("1B"));
        
        AddLabel(menu, "--- 随机刷新 ---");
        AddBtn(menu, "🔄 彻底重刷当前地图", () => MapSwitcher.RerollMapCompletely());

        menu.Visible = true;
    }

    private static void AddBtn(Node parent, string text, Action onClick)
    {
        Button b = new Button();
        b.Text = text;
        // 【修正】高度改为正数 45
        b.CustomMinimumSize = new Vector2(220, 45); 
        b.Pressed += onClick;
        parent.AddChild(b);
    }

    private static void AddLabel(Node parent, string text)
    {
        Label l = new Label();
        l.Text = text;
        // 使用富文本标签样式，让标题更显眼
        l.HorizontalAlignment = HorizontalAlignment.Center;
        l.Text = $"[gold]{text}[/gold]"; 
        parent.AddChild(l);
    }
}