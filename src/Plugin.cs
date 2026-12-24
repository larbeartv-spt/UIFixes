using System;
using System.Linq;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Comfort.Common;
using EFT;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine.EventSystems;

namespace UIFixes;

[BepInPlugin("com.tyfon.uifixes", PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.sptushonka.core")] // Continues async methods on the main thread
[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("xyz.pit.fireteam", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.lacyway.mc", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.bepis.bepinex.configurationmanager", BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BasePlugin
{
    public static Plugin Instance;

    public ManualLogSource Logger => Log;

    public override void Load()
    {
        Instance = this;

        Settings.Init(Config);

        if (FikaPresent())
        {
#if FIKA
            Fika.Sync.Init();
#else
            Logger.LogWarning("Fika found, but this build has no settings sync for Fika");
#endif
        }

        TryEnable(NetworkTransactionWatcher.Enable);
        TryEnable(ConfirmDialogKeysPatches.Enable);
        TryEnable(MailPatches.Enable);
        TryEnable(FixTooltipPatches.Enable);
        TryEnable(QuickAccessPanelPatches.Enable);
        TryEnable(FocusFleaOfferNumberPatches.Enable);
        TryEnable(HideoutSearchPatches.Enable);
        TryEnable(HideoutLevelPatches.Enable);
        TryEnable(InspectWindowResizePatches.Enable);
        TryEnable(InspectWindowStatsPatches.Enable);
        TryEnable(new RemoveDoorActionsPatch().Enable);
        TryEnable(ScrollPatches.Enable);
        TryEnable(StackFirItemsPatches.Enable);
        TryEnable(SwapPatches.Enable);
        TryEnable(SyncScrollPositionPatches.Enable);
        TryEnable(new TransferConfirmPatch().Enable);
        TryEnable(PlayerModelViewPatches.Enable);
        TryEnable(WeaponPresetConfirmPatches.Enable);
        TryEnable(WeaponZoomPatches.Enable);
        TryEnable(WeaponPanPatches.Enable);
        TryEnable(WeaponPreviewPatches.Enable);
        TryEnable(new MoveTaskbarPatch().Enable);
        TryEnable(FixFleaPatches.Enable);
        TryEnable(FleaPrevSearchPatches.Enable);
        TryEnable(KeepOfferWindowOpenPatches.Enable);
        TryEnable(AddOfferClickablePricesPatches.Enable);
        TryEnable(new AssortUnlocksPatch().Enable); // TODO: Implement server side
        TryEnable(new AutofillQuestItemsPatch().Enable);
        TryEnable(ContextMenuPatches.Enable);
        TryEnable(TradingAutoSwitchPatches.Enable);
        TryEnable(AddOfferRememberAutoselectPatches.Enable);
        TryEnable(KeepMessagesOpenPatches.Enable);
        TryEnable(TradeQuantityPatches.Enable);
        TryEnable(RememberRepairerPatches.Enable);
        TryEnable(new GridWindowButtonsPatch().Enable);
        TryEnable(MagPresetsPatches.Enable);
        TryEnable(WindowPatches.Enable);
        TryEnable(ContextMenuShortcutPatches.Enable);
        TryEnable(OpenSortingTablePatches.Enable);
        TryEnable(LoadAmmoInRaidPatches.Enable);
        TryEnable(MultiSelectPatches.Enable);
        TryEnable(LoadMultipleMagazinesPatches.Enable);
        TryEnable(UnloadAmmoPatches.Enable);
        TryEnable(FixTraderControllerPatches.Enable);
        TryEnable(new PutToolsBackPatch().Enable);
        TryEnable(RebindConsumablesPatches.Enable);
        TryEnable(AimToggleHoldPatches.Enable);
        TryEnable(ReorderGridsPatches.Enable);
        TryEnable(GPCoinPatches.Enable);
        TryEnable(FleaSlotSearchPatches.Enable);
        TryEnable(FilterOutOfStockPatches.Enable);
        TryEnable(SortPatches.Enable);
        TryEnable(ReloadInPlacePatches.Enable);
        TryEnable(BarterOfferPatches.Enable);
        TryEnable(CursorPatches.Enable);
        TryEnable(LimitDragPatches.Enable);
        TryEnable(HideoutCameraPatches.Enable);
        TryEnable(WeaponModdingPatches.Enable);
        TryEnable(TagPatches.Enable);
        TryEnable(TacticalBindsPatches.Enable);
        TryEnable(new OperationQueuePatch().Enable);
        TryEnable(SliderPatches.Enable);
        TryEnable(DropdownPatches.Enable);
        TryEnable(new FixPlayerInspectPatch().Enable);
        TryEnable(QuestKeysPatches.Enable);
        TryEnable(new ModifyUnsearchedContainerPatch().Enable);
        TryEnable(RemoveAdsPatches.Enable);
        TryEnable(TraderAvatarPatches.Enable);
        TryEnable(FilterStockPresetsPatches.Enable);
        TryEnable(WishlistPatches.Enable);
        TryEnable(StashSearchPatches.Enable);
        TryEnable(InternalMagPatches.Enable);
        TryEnable(TextboxPatches.Enable);
        TryEnable(VariableScopeFixPatches.Enable);
        TryEnable(new TransferMergePatch().Enable);
        TryEnable(GridHighlightPatches.Enable);
        TryEnable(QueueInputPatches.Enable);
        TryEnable(new CompassGogglesPatch().Enable);
        TryEnable(new FixGridPrepareItemsPatch().Enable);
        TryEnable(new FixTraderFiltersPatch().Enable);
        TryEnable(QuickMovePreviewPatches.Enable);
        TryEnable(new RotateKeybindPatch().Enable);
        TryEnable(new HideInviteUIPatch().Enable);
        TryEnable(ServicesPatches.Enable);

        ModulePatch.Summarise(PluginInfo.PLUGIN_NAME);
        Logger.LogInfo($"[diag] {PluginInfo.PLUGIN_VERSION} loaded, {_failed} feature(s) could not start");

        IL2CPPChainloader.Instance.Finished += CheckForOldInterop;
    }

    // One broken feature shouldn't take the rest of the mod with it
    private void TryEnable(Action enable)
    {
        try
        {
            enable();
        }
        catch (Exception ex)
        {
            _failed++;
            Logger.LogError($"[diag] A feature could not start ({enable.Method.DeclaringType?.Name}): {ex}");
        }
    }

    private int _failed;

    public static bool InRaid()
    {
        var instance = Singleton<AbstractGame>.Instance;
        return instance != null && instance.InRaid;
    }

    public static bool TextboxActive()
    {
        return EventSystem.current?.currentSelectedGameObject != null &&
            EventSystem.current.currentSelectedGameObject.activeInHierarchy &&
            EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() != null;
    }

    private void CheckForOldInterop()
    {
        var pluginsWithOldDependency = IL2CPPChainloader.Instance.Plugins.Values.Where(p => p.Dependencies.Any(d => d.DependencyGUID == "Tyfon.UIFixes"));
        if (pluginsWithOldDependency.Any())
        {
            var names = string.Join(",", [.. pluginsWithOldDependency.Select(p => p.Metadata.Name)]);
            Logger.LogWarning($"The following client mods depend on an old version of UI Fixes, and need to update their dependency GUID to 'com.tyfon.uifixes': {names}");
        }
    }

    private static bool? IsFikaPresent;
    private static readonly SemanticVersioning.Version MinimumFikaVersion = new("3.0.0");

    public static bool FikaPresent()
    {
        if (!IsFikaPresent.HasValue)
        {
            if (IL2CPPChainloader.Instance.Plugins.TryGetValue("com.fika.core", out BepInEx.PluginInfo pluginInfo))
            {
                if (pluginInfo.Metadata.Version < MinimumFikaVersion)
                {
                    Instance.Logger.LogError($"Unsupported Fika version! {MinimumFikaVersion} or newer is required");
                }

                IsFikaPresent = true;
            }
            else
            {
                IsFikaPresent = false;
            }
        }

        return IsFikaPresent.Value;
    }

    private static bool? IsMergeConsumablesPresent;

    public static bool MergeConsumablesPresent()
    {
        if (!IsMergeConsumablesPresent.HasValue)
        {
            IsMergeConsumablesPresent = IL2CPPChainloader.Instance.Plugins.ContainsKey("com.lacyway.mc");
        }

        return IsMergeConsumablesPresent.Value;
    }

    private static bool? IsPITFireteamPresent;

    public static bool PITFireteamPresent()
    {
        if (!IsPITFireteamPresent.HasValue)
        {
            IsPITFireteamPresent = IL2CPPChainloader.Instance.Plugins.ContainsKey("xyz.pit.fireteam");
        }

        return IsPITFireteamPresent.Value;
    }
}