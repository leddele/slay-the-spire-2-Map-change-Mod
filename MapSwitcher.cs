using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.Screens.Map; 
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace MyMapMod;

public static class MapSwitcher
{
    // 定义一个全局变量，记录重刷次数
    public static int MapRerollOffset = 0;


    public static async void SwitchActVariant(string mode)
    {
        try {
            var rm = RunManager.Instance;
            var state = GetState();
            if (state == null) return;

            ActModel targetAct = (mode == "1A") ? ModelDb.Act<Overgrowth>() : ModelDb.Act<Underdocks>();
            ActModel mutableAct = targetAct.ToMutable();

            mutableAct.GenerateRooms(state.Rng.UpFront, state.UnlockState, state.Players.Count > 1);
            state.SetActDebug(mutableAct);
            
            ClearMapCache(rm, state.CurrentActIndex);

    
            await rm.GenerateMap();
            
            RefreshUI(state);
            GD.Print($"[MapMod] 切换至: {targetAct.Id.Entry}");
        } catch (Exception e) { GD.PrintErr("[MapMod] Switch Error: " + e.Message); }
    }

    public static async void RerollMapCompletely()
    {
        try {
            var rm = RunManager.Instance;
            var state = GetState();
            if (state == null) return;

            // 每次点击，让偏移量 +1
            MapRerollOffset++;

        
            state.Act.GenerateRooms(state.Rng.UpFront, state.UnlockState, state.Players.Count > 1);

            ClearMapCache(rm, state.CurrentActIndex);

            // 触发重建。
            await rm.GenerateMap();
            
            RefreshUI(state);
            GD.Print($"[MapMod] 地图已彻底重构！当前偏移量: {MapRerollOffset}");
        } catch (Exception e) { GD.PrintErr("[MapMod] Reroll Error: " + e.Message); }
    }

    private static RunState? GetState() => AccessTools.Property(typeof(RunManager), "State").GetValue(RunManager.Instance) as RunState;

    private static void ClearMapCache(RunManager rm, int actIndex)
    {
        try {
            var savedMaps = AccessTools.Field(typeof(RunManager), "SavedMapsToLoad").GetValue(rm) as Dictionary<int, SerializableActMap>;
            if (savedMaps != null && savedMaps.ContainsKey(actIndex)) {
                savedMaps.Remove(actIndex);
            }
        } catch { /* 忽略缓存清理错误 */ }
    }

    private static void RefreshUI(RunState state)
    {
        SceneTree tree = Engine.GetMainLoop() as SceneTree;
        if (tree == null) return;

        var mapScreenNode = tree.Root.FindChild("NMapScreen", true, false);
        if (mapScreenNode is NMapScreen screen) screen.SetMap(state.Map, state.Rng.Seed, true);

        tree.Root.FindChild("BossIcon", true, false)?.Call("RefreshBossIcon");
    }
}