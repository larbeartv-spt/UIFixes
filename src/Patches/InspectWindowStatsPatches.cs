using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using EFT.Utilities;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UIFixes;

public static class InspectWindowStatsPatches
{
    public static void Enable()
    {
        new CalculateModStatsPatch().Enable();
        new CompareModStatsPatch().Enable();
        new AddShowHideModStatsButtonPatch().Enable();
        new FormatCompactValuesPatch().Enable();
        new FormatFullValuesPatch().Enable();
        new FixDurabilityBarPatch().Enable();

        new HighlightSlotsPatch().Enable();
        new HighlightFilledSlotsPatch().Enable();

        new FixTraderCompatWithPatch().Enable();
    }

    // Mods don't include the stats of what's attached to them. Lend the mod the combined attributes while the game creates the stat panels
    public class CalculateModStatsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemSpecificationPanel), nameof(ItemSpecificationPanel.RecreateAttributeBars));
        }

        [PatchPrefix]
        public static void Prefix(ItemSpecificationPanel __instance, ref Il2CppSystem.Collections.Generic.List<ItemAttribute> __state)
        {
            if (Settings.ShowModStats.Value && __instance._item is Mod mod)
            {
                __state = mod.Attributes;
                mod.Attributes = GetDeepAttributes(mod);
            }
        }

        [PatchFinalizer]
        public static void Finalizer(ItemSpecificationPanel __instance, Il2CppSystem.Collections.Generic.List<ItemAttribute> __state)
        {
            if (__state != null)
            {
                __instance._item.Attributes = __state;
            }
        }
    }

    // The fundamental thing about mods is that unlike weapons, armor, etc, they do not change their own attributes when they "accept" inner mods.
    // I guess weapons figure out their stats by deeply iterating all mods, rather than just their direct mods
    // As a result, the compare method that works with weapons/armor doesn't work with mods. Normally, it "adds" the mod, clones the result, then reverts the "add". Hence
    // the compareItem is the item with the mods. But again, as mods don't change their values, we see no change.
    // compareItem is always a clone, so it can simply keep the deep attributes
    public class CompareModStatsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemSpecificationPanel), nameof(ItemSpecificationPanel.Compare));
        }

        [PatchPrefix]
        public static void Prefix(Item compareItem)
        {
            if (compareItem == null)
            {
                return;
            }

            if (Settings.ShowModStats.Value && compareItem is Mod)
            {
                compareItem.Attributes = GetDeepAttributes(compareItem);
            }

            // Armor points is added in RecreateAttributeBars, but not in other places so it's missed by compare
            var armorComponents = compareItem.GetItemComponentsInChildren<ArmorComponent>(true).Where(c => c.ArmorClass > 0).ToArray();
            if (armorComponents.Length > 0)
            {
                float maxDurability = armorComponents.Sum(c => c.Repairable.Durability);

                compareItem.Attributes.Insert(0, new ItemAttribute(EItemAttributeId.ArmorPoints.ToIl2CppEnum())
                {
                    Name = EItemAttributeId.ArmorPoints.GetName(),
                    Base = Constant(maxDurability),
                    StringValue = Constant(Math.Round(maxDurability, 1).ToString(CultureInfo.InvariantCulture)),
                    DisplayType = Compact
                });
            }
        }
    }

    public class AddShowHideModStatsButtonPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemSpecificationPanel), nameof(ItemSpecificationPanel.InitInteractionButtonsPanel));
        }

        private static readonly Il2CppSystem.Action ToggleModStats = new Action(() => Settings.ShowModStats.Value = !Settings.ShowModStats.Value);

        private static string GetLabel()
        {
            return Settings.ShowModStats.Value ? "HIDE MOD STATS" : "SHOW MOD STATS";
        }

        [PatchPostfix]
        public static void Postfix(ItemSpecificationPanel __instance, ContextInteractions<EItemInfoButton> contextInteractions)
        {
            if (__instance._item is not Mod)
            {
                return;
            }

            var buttonsContainer = __instance._interactionButtonsContainer;

            ContextMenuButton toggleButton = null;

            // Listen to the setting and the work there to handle multiple windows open at once
            void OnSettingChanged(object sender, EventArgs args)
            {
                var text = toggleButton._text;
                text.text = GetLabel();

                __instance.RecreateAttributeBars(); // rebuild stat panels
            }
            Settings.ShowModStats.SettingChanged += OnSettingChanged;

            void CreateButton()
            {
                Sprite sprite = ResourcesCache.Pop<Sprite>("Characteristics/Icons/Modding");
                toggleButton = (ContextMenuButton)UnityEngine.Object.Instantiate(buttonsContainer._buttonTemplate, buttonsContainer._buttonsContainer, false);
                toggleButton.Show(GetLabel(), null, sprite, ToggleModStats, null);
                toggleButton.transform.SetSiblingIndex(toggleButton.transform.GetSiblingIndex() - 1);
                buttonsContainer.BindButton(toggleButton); // add to disposable list
            }

            // Subscribe to redraws to recreate when mods get dropped in
            Action onRedraw = CreateButton;
            contextInteractions.OnRedrawRequired += onRedraw;

            // And unsubscribe when the window goes away
            buttonsContainer.UI.OnDispose(() =>
            {
                contextInteractions.OnRedrawRequired -= onRedraw;
                Settings.ShowModStats.SettingChanged -= OnSettingChanged;

                // onRedraw is never freed, don't let it hold on to these
                __instance = null;
                contextInteractions = null;
                buttonsContainer = null;
                toggleButton = null;
            });

            CreateButton();
        }
    }

    public class FormatCompactValuesPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(CompactCharacteristicPanel), nameof(CompactCharacteristicPanel.SetValues));
        }

        [PatchPostfix]
        public static void Postfix(CompactCharacteristicPanel __instance)
        {
            try
            {
                FormatText(__instance, __instance.ValueText);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
            }
        }
    }

    public class FormatFullValuesPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(CharacteristicPanel), nameof(CharacteristicPanel.SetValues));
        }

        [PatchPostfix]
        public static void Postfix(CharacteristicPanel __instance)
        {
            try
            {
                RestoreDecimals(__instance);
                FormatText(__instance, __instance.ValueText, true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
            }
        }

        // The game rounds the difference to an int, which loses the small ones. Write it again with ToString("0.0#")
        private static void RestoreDecimals(CharacteristicPanel panel)
        {
            if (!panel.Examined || panel.Current == null || panel.Delta == null ||
                panel.ItemAttribute is not RangedItemAttribute attribute || panel.CompareItemAttribute is not RangedItemAttribute compareAttribute)
            {
                return;
            }

            float difference = (compareAttribute.Base.Invoke() * compareAttribute.Delta.Invoke()) - (attribute.Base.Invoke() * attribute.Delta.Invoke());
            if (Math.Abs(difference) <= Mathf.Epsilon)
            {
                return;
            }

            string text = panel.ValueText.text;
            int index = text.LastIndexOf('(');
            if (index >= 0)
            {
                string sign = difference > 0 ? "+" : "";
                panel.ValueText.text = text[..index] + "(" + sign + difference.ToString("0.0#", CultureInfo.InvariantCulture) + ")";
            }
        }
    }

    // Bar width is currently set to durability/100, and that 100 is pretty much hardcoded by the client
    // Just clamp the bar to keep it from overflowing
    public class FixDurabilityBarPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(DurabilityPanel), nameof(DurabilityPanel.SetValues));
        }
        [PatchPostfix]
        public static void Postfix(DurabilityPanel __instance)
        {
            __instance.Current.rectTransform.anchorMax = new Vector2(
                Mathf.Min(__instance.Current.rectTransform.anchorMax.x, 1f),
                __instance.Current.rectTransform.anchorMax.y);
        }
    }

    // Highlight compatible slots when dragging mods. Built into the game already, just need to register the inspect window SlotViews
    public class HighlightSlotsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemSpecificationPanel), nameof(ItemSpecificationPanel.Show));
        }

        [PatchPostfix]
        public static void Postfix(ItemSpecificationPanel __instance, ItemContext itemContext, ItemUiContext itemUiContext)
        {
            if (!Settings.HighlightEmptySlots.Value)
            {
                return;
            }

            itemUiContext.RegisterView(itemContext);
            __instance.UI.OnDispose(() => itemUiContext.UnregisterView(itemContext));
        }
    }

    public class HighlightFilledSlotsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(SlotView), nameof(SlotView.CheckAcceptHandler));
        }

        [PatchPostfix]
        public static void Postfix(SlotView __instance, DragItemContext dragItemContext)
        {
            if (!Settings.HighlightFilledSlots.Value)
            {
                return;
            }

            if (__instance.Slot == null || dragItemContext == null || __instance.Slot.ContainedItem == null)
            {
                return;
            }

            Slot originalSlot = __instance.Slot;
            __instance.Slot = new Slot(originalSlot, originalSlot.ParentItem as CompoundItem);
            __instance.HighlightItemViewPosition(dragItemContext, null, true);
            __instance.Slot = originalSlot;
        }
    }

    public class FixTraderCompatWithPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.FirstMethod(typeof(ItemUiContext), m => m.Name == "Configure" && m.GetParameters().Any(p => p.Name == "equipment"));
        }

        [PatchPrefix]
        public static void Prefix(ItemController itemController, ref InventoryEquipment equipment)
        {
            if (equipment == null && itemController is InventoryController inventoryController)
            {
                equipment = inventoryController.Inventory.Equipment;
            }
        }
    }

    // These fields are percents, but have been manually multipied by 100 already
    private static readonly EItemAttributeId[] NonPercentPercents = [EItemAttributeId.ChangeMovementSpeed, EItemAttributeId.ChangeTurningSpeed, EItemAttributeId.Ergonomics];

    private static void FormatText(CompactCharacteristicPanel panel, TextMeshProUGUI textMesh, bool fullBar = false)
    {
        // Comparisons are shown as <value>(<changed>)
        // <value> is from each attribute type's StringValue() function, so is formatted *mostly* ok
        // <changed> is just naively formatted with ToString("F2"), so I have to figure out what it is and fix that
        // This method is a gnarly pile of regex and replacements, blame BSG
        if (!Settings.StyleItemPanel.Value)
        {
            return;
        }

        // These come from CompactCharacteristicPanel._increasingColor and _decreasingColor, which are hardcoded. Hardcoding here too because 
        // CharacteristicPanel doesn't define and you get clear
        const string increasingColorHex = "#5EC1FF";
        const string decreasingColorHex = "#C40000";

        string text = textMesh.text;
        ItemAttribute attribute = panel.ItemAttribute;

        // Holy shit did they mess up MOA. Half of the calculation is done in the StringValue() method, so calculating delta from Base() loses all that
        // Plus, they round the difference to the nearest integer (!?)
        // Completely redo it
        if (attribute.GetId() == EItemAttributeId.CenterOfImpact)
        {
            var compareAttribute = panel.CompareItemAttribute;
            if (compareAttribute != null)
            {
                string currentStringValue = attribute.StringValue.Invoke();
                var moaMatch = Regex.Match(currentStringValue, @"^(\S+)");
                if (TryParse(moaMatch.Groups[1].Value, out float moa))
                {
                    string compareStringValue = compareAttribute.StringValue.Invoke();
                    moaMatch = Regex.Match(compareStringValue, @"^(\S+)");
                    if (TryParse(moaMatch.Groups[1].Value, out float compareMoa))
                    {
                        float delta = compareMoa - moa;
                        string final = currentStringValue;
                        if (Math.Abs(delta) > 0)
                        {
                            string sign = delta > 0 ? "+" : "";
                            string color = (attribute.LessIsGood && delta < 0) || (!attribute.LessIsGood && delta > 0) ? increasingColorHex : decreasingColorHex;
                            final += " <color=" + color + ">(" + sign + delta.ToString("0.0#", CultureInfo.InvariantCulture) + ")</color>";
                        }

                        textMesh.text = final;
                        return;
                    }
                }
            }
        }

        // Some percents are formatted with ToString("P1"), which puts a space before the %. These are percents from 0-1, so the <changed> value need to be converted
        var match = Regex.Match(text, @" %\(([+-].*)\)");
        if (match.Success)
        {
            // If this fails to parse, I don't know what it is, leave it be
            if (TryParse(match.Groups[1].Value, out float value))
            {
                string sign = value > 0 ? "+" : "";
                string color = (attribute.LessIsGood && value < 0) || (!attribute.LessIsGood && value > 0) ? increasingColorHex : decreasingColorHex;

                // Except some that have a space weren't actually formatted with P1 and are 0-100 with a manually added " %"
                text = attribute.GetId() is EItemAttributeId id && NonPercentPercents.Contains(id)
                    ? Regex.Replace(text, @"%\([+-].*\)", "%<color=" + color + ">(" + sign + value.ToString(CultureInfo.InvariantCulture) + "%)</color>")
                    : Regex.Replace(text, @"%\([+-].*\)", "%<color=" + color + ">(" + sign + value.ToString("P1", CultureInfo.InvariantCulture) + ")</color>");
            }
        }
        else
        {
            // Others are rendered as num + "%", so there's no space before the %. These are percents but are from 0-100, not 0-1.
            match = Regex.Match(text, @"(\S)%\(([+-].*)\)");
            if (match.Success)
            {
                // If this fails to parse, I don't know what it is, leave it be
                if (TryParse(match.Groups[2].Value, out float value))
                {
                    string sign = value > 0 ? "+" : "";
                    string color = (attribute.LessIsGood && value < 0) || (!attribute.LessIsGood && value > 0) ? increasingColorHex : decreasingColorHex;
                    text = Regex.Replace(text, @"(\S)%\(([+-].*)\)", match.Groups[1].Value + "%<color=" + color + ">(" + sign + value.ToString(CultureInfo.InvariantCulture) + "%)</color>");
                }
            }
            else
            {
                // Finally the ones that aren't percents
                match = Regex.Match(text, @"\(([+-].*)\)");
                if (match.Success)
                {
                    // If this fails to parse, I don't know what it is, leave it be
                    if (TryParse(match.Groups[1].Value, out float value))
                    {
                        string sign = value > 0 ? "+" : "";
                        string color = (attribute.LessIsGood && value < 0) || (!attribute.LessIsGood && value > 0) ? increasingColorHex : decreasingColorHex;
                        if (fullBar && Math.Abs(value) >= 1)
                        {
                            // Fullbar rounds to nearest int, but I restored the decimals. Round it again, but only if the value won't just round to 0
                            value = Mathf.RoundToInt(value);
                        }
                        text = Regex.Replace(text, @"\(([+-].*)\)", "<color=" + color + ">(" + sign + value.ToString(CultureInfo.InvariantCulture) + ")</color>");
                    }
                }
            }
        }

        // Remove trailing 0s
        text = StatText.RemoveTrailingZeros(text);

        // Fix spacing
        text = text.Replace(" %", "%");
        text = text.Replace("(", " (");

        textMesh.text = text;
    }

    private static bool TryParse(string text, out float value)
    {
        return float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value);
    }

    // Need to unbox the id since it's of type Enum for some reason
    private static EItemAttributeId? GetId(this ItemAttribute attribute)
    {
        // TryUnbox is not in every SPT 5.0 build's Il2CppInterop, so check the type by hand
        var id = attribute.Id;
        if (id == null || Il2CppInterop.Runtime.IL2CPP.il2cpp_object_get_class(id.Pointer) != Il2CppInterop.Runtime.Il2CppClassPointerStore<EItemAttributeId>.NativeClassPtr)
        {
            return null;
        }

        return id.Unbox<EItemAttributeId>();
    }

    private static readonly Il2CppSystem.Func<EItemAttributeDisplayType> Compact = new Func<EItemAttributeDisplayType>(() => EItemAttributeDisplayType.Compact);

    // A delegate passed to the game is never freed. The same values keep coming back, so reuse the delegates that return them
    private static readonly Dictionary<float, Il2CppSystem.Func<float>> Numbers = [];
    private static readonly Dictionary<string, Il2CppSystem.Func<string>> Texts = [];

    private static Il2CppSystem.Func<float> Constant(float value)
    {
        if (!Numbers.TryGetValue(value, out var func))
        {
            func = Numbers[value] = new Func<float>(() => value);
        }

        return func;
    }

    private static Il2CppSystem.Func<string> Constant(string value)
    {
        if (!Texts.TryGetValue(value, out var func))
        {
            func = Texts[value] = new Func<string>(() => value);
        }

        return func;
    }

    // The item's own attributes, with the compact ones of everything attached to it added in
    private static Il2CppSystem.Collections.Generic.List<ItemAttribute> GetDeepAttributes(Item item)
    {
        List<ItemAttribute> attributes = [.. item.Attributes];
        foreach (Item subItem in item.GetAllItems()) // This get all items, recursively
        {
            if (subItem == item)
            {
                continue;
            }

            foreach (ItemAttribute attribute in subItem.Attributes)
            {
                if (attribute.DisplayType.Invoke() != EItemAttributeDisplayType.Compact)
                {
                    continue;
                }

                var id = attribute.GetId();
                int index = attributes.FindIndex(a => a.GetId() == id && a.DisplayType.Invoke() == EItemAttributeDisplayType.Compact);
                if (index < 0)
                {
                    attributes.Add(attribute);
                }
                else
                {
                    attributes[index] = CombineAttributes(attributes[index], attribute);
                }
            }
        }

        return attributes.ToIl2CppList();
    }

    private static ItemAttribute CombineAttributes(ItemAttribute first, ItemAttribute second)
    {
        float value = first.Base.Invoke() + second.Base.Invoke();
        string text;

        switch (first.GetId())
        {
            case EItemAttributeId.EffectiveDist:
            case EItemAttributeId.SightingRange:
                value = Math.Max(first.Base.Invoke(), second.Base.Invoke());
                text = value.ToString(CultureInfo.InvariantCulture);
                break;
            case EItemAttributeId.Accuracy:
            case EItemAttributeId.Recoil:
                text = value.ToString(CultureInfo.InvariantCulture) + "%";
                break;
            case EItemAttributeId.Loudness:
            case EItemAttributeId.Ergonomics:
            case EItemAttributeId.Velocity:
                text = value.ToString(CultureInfo.InvariantCulture);
                break;
            case EItemAttributeId.DurabilityBurn:
            case EItemAttributeId.HeatFactor:
            case EItemAttributeId.CoolFactor:
                text = value.ToString("P1", CultureInfo.InvariantCulture);
                break;
            default:
                return first;
        }

        ItemAttribute combined = first.Clone();
        combined.Base = Constant(value);
        combined.StringValue = Constant(text);

        return combined;
    }
}