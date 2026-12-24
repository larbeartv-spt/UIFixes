using System.Reflection;
using EFT.InputSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace UIFixes;

public static class TextboxPatches
{
    public static void Enable()
    {
        new SuppressAlphanumericCommandsPatch().Enable();
    }

    public class SuppressAlphanumericCommandsPatch : ModulePatch
    {
        private static int CheckedFrame = -1;
        private static bool TextboxActive;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(InputKey), nameof(InputKey.Update));
        }

        [PatchPrefix]
        public static bool Prefix(InputKey __instance)
        {
            if (!Settings.SuppressKeybindsInTextbox.Value)
            {
                return true;
            }

            if (__instance.Key < KeyCode.Alpha0 || __instance.Key > KeyCode.Tilde)
            {
                return true;
            }

            // The console has a textbox of its own, and this is the key that closes it again
            if (__instance.Key == KeyCode.BackQuote)
            {
                return true;
            }

            // This runs for every key on every frame
            int frame = Time.frameCount;
            if (CheckedFrame != frame)
            {
                CheckedFrame = frame;
                TextboxActive = Plugin.TextboxActive();
            }

            if (!TextboxActive)
            {
                return true;
            }

            // What the game does for a key that isn't pressed
            __instance.Press = __instance.Press is EKeyPress.Down or EKeyPress.Hold ? EKeyPress.Up : EKeyPress.None;
            return false;
        }
    }
}