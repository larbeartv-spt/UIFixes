# UI Fixes: unofficial SPT 5.0 build

An unofficial SPT 5.0 build of **[UI Fixes](https://github.com/tyfon7/UIFixes)** by **Tyfon**. All credit for the mod goes to them. They did not make or check this build, so please don't ask them for support.

The port to 5.0 is by **[Hazeofdream](https://github.com/Hazeofdream/UIFixes/tree/5.0)**. This build adds small changes made with Claude, Anthropic's AI model:

- It builds without Fika. The download has **no Fika (co-op) settings sync**.
- It also builds for the 5.0 beta of 9 December 2026.
- `~` closes the console again. "Block Keybinds While Typing" was catching it.
- Dragging items no longer piles up white numbers on them.
- The flea back button no longer shows a leftover "your level" label in Russian.
- The sort button is left to Stash Management Helper when that mod is installed, so stacks aren't merged twice.
- If something goes wrong while the game looks for a spot for your old magazine during a reload, that magazine is put back.
- The log says how many features could not start, and why two items can't be swapped.

Good to know: cases need **Alt** held while you drop them to swap, because the game puts one inside the other. The flea back button only counts searches like "Filter by item", not typing or browsing.

Tested in my own game on SPT 5.0.0: stash, flea market and raids on Shoreline and Customs. Report bugs under Issues here with your `BepInEx\LogOutput.log`, and check it for your Windows username first.

> **SPT 5.0.0** (EFT 1.3.5.1.48982). Back up your profile (`SPT_Runtime\user\profiles`) before installing. This mod moves items in your stash.

License: MIT, the same as the original. See `LICENSE`.

The original description follows.

---

# UI Fixes

Quality of life improvements and fixes for SPT

_Tarkov is full of annoyances, but we can fix them! Sometimes._

✨ Recently added

## Installation

Requires SPT 5.0. Extract the zip from Releases into your SPT folder. It contains:

- `BepInEx/plugins/Tyfon.UIFixes/` - the client mod
- `SPT_Runtime/user/mods/Tyfon.UIFixes.Server/` - the server mod

Versions for SPT 4.x do not work on SPT 5.0. If you copied one over, delete `Tyfon.UIFixes.dll` and `Tyfon.UIFixes.Net.dll` from `BepInEx/plugins` itself.

## Added features

New UI features enabled by this mod

- Multiselect - select multiple items at once with shift-click or dragging a selection box
    - Move items around as a group, drop them into containers, place them in grids
    - Ctrl-click and Alt-click to quick move or equip them all. Compatible with Quick Move to Containers!
    - Context menu to insure, equip, unequip, load/unload ammo, install/uninstall, pin, and lock all at once
- Swap items in place - drag one item over another to swap their locations!
- Flea market history - press the new back button to go back to the previous search
- Linked flea search from empty slots - find mods that fit that specific slot
- Keybinds for most context menu actions
- Toggle/Hold input - tap a key for "Press" mechanics, hold the key for "Continuous" mechanics
    - Can be set for aiming, sprinting, tactical devices, headlights, and goggles/faceshields, and ✨ interact/place quest item
- ✨ Highlight quick-move and quick-equip destination
- ✨ Window manager remembers the status and location of open containers and inspect windows

## Improved features

Existing SPT features made better

#### Inventory

- Modify equipped weapons
- Home/End, PageUp/PageDown also work in the hideout and the task list
- Customizable mouse scrolling speed
- Moving stacks into containers always moves entire stack
- Items made stackable by other mods follow normal stacking behavior
- Synchronize stash scroll position everywhere your stash is visible
- Insure and repair items directly from the context menu
- Load ammo via context menu _in raid_
- Load ammo preset will pull ammo from inventory, not just stash
- Multi-grid vest and backpack grids reordered to be left to right, top to bottom
- Vests and backpacks are taggable
- Sorting will stack and combine stacks of items
- Open->All context flyout that will recursively open nested containers to get at that innermost bag
- Improve modding/preset dropdown usability
- Enable context menu while searching (off by default)
- ✨ Search In Stash - add item context menu to open the search window for that item
- ✨ Rebind rotate key

#### Inspect windows

- Show the total stats (including sub-mods) when inspecting mods (optional, toggleable _in_ the inspect pane with a new button)
- See stats change as you add/remove mods, with color-coded deltas
- Highlight empty slots when you drag items that can be attached there
- Remember last window size when you change it, with restore button to resize to default
- Move left and move right buttons + keybinds to quickly snap inspect windows to the left or right half of the screen, for easy comparisons
- Auto-expand descriptions when possible (great for showing extra text from mods like Item Info)
- Quickbinds will not be removed from items you keep when you die
- Compatible slots are now outlined in green, like the paper doll already does
- ✨ Resize fonts for stats and description

#### Traders

- Autoselect quest items when turning in
- Repair window remembers last used repairer, and actually updates the repair amount when you switch repairers
- More icons on trader avatars - when their only new quests are operational (dailies/weeklies)
- Trader window remembers which tab you had open, and can optionally remember which trader you last looked at even when you completely close the trading screen

#### Flea market

- Auto-expand categories when there's space to do so
- Locked trader item tooltip reveals which specific quest will unlock it
- Option to keep the Add Offer window open after placing your offer
- Set prices in the Add Offer window by clicking the min/avg/max market prices (multiplies for bulk orders)
- Autoselect Similar checkbox is remembered across sessions and application restarts
- Replace barter offers icons with actual item images, plus owned/required counts on expansion, color-coded if you own the items needed
- Clears filters for you when you type in search bar and there's no match

#### Weapon modding/presets

- Weapons can grow left or up, not just right and down
- Enable zooming with mousewheel
- Skip needless unsaved changes warnings when not actually closing the screen
- Saving the current preset is now one-click; you don't have to confirm the name. That's what Save As... is for.
- Open build window can filter out stock presets so you only see yours

#### Hideout

- Remember window state when you leave hideout without closing (e.g. when searching for a recipe item on flea)
- Tools used in crafting will be returned to the container they were in

#### In raid

- Quickbind tactical devices to control them individually
- Option to make unequipped weapons moddable in raid, optionally with multitool
- Reloading will swap magazines in-place, instead of dropping them on the ground when there's no room
- Grenade (✨ and consumable) quickbinds will transfer to the next grenade of the same type after throwing
- ✨ Queued input
    - Holding certain actions (aim, reload, hold breath) during some other action will cause you to immediately do it when the current action is complete

#### Mail

- The messages window stays open when you return from transfering items
- ✨ Attachment icon now tracks attachments, not just _new_ attachments.

#### Misc

- Confirm dialogs with Return/Enter/Space instead of just Y
- Close modal dialogs by clicking outside of them
- Sensible autofocus of textboxes in various dialogs
- Unlock cursor in windowed/borderless modes when in a menu
- Many little UI tweaks to tighten up the graphics

## Fixes

Fixing bugs that BSG won't or can't

#### Inventory

- Fix item tooltips disapparing if your mouse goes through the Quest/FoundInRaid icon (great for MoreCheckmarks)
- Fix windows appearing partially offscreen
- Fix modding/preset UI breaking when you click not allowed (red outlined) items
- Fix trader items not showing "Compatible with Available" with your items
- ✨ Disassemble weapon actually works
- ✨ Debounce duplicate quest notifications and their ear-splitting sounds
- ✨ Block alphanumeric keybinds when you're typing in a textbox

#### Hideout

- Fix top-down camera panning around when you're in a menu

#### In raid

- Remove the unimplemented door actions like "Bang & clear" that are never going to happen
- Fix the keybind for weapons always showing up as 1, 2, and 3. Now shows your actual keybind like every other slot
- Fix issue where clicking the eye at the wrong time during raid load would break your equipment UI for the rest of the raid
- ✨ Fix not putting your compass away when swapping weapons

#### Mail

- Skips "You can return to this later" warnings when not transferring all items
- "Receive All" button no longer shows up when there is nothing to receive

## Interop

UI Fixes offers interop with other mods that want to use the multi-select functionality, _without_ taking a hard dependency on `Tyfon.UIFixes.dll`.

To do this, simply download and add [MultiSelectInterop.cs](src/Multiselect/MultiSelectInterop.cs) to your client project. It will take care of testing if UI Fixes is present and, using reflection, interoping with the mod.

MultiSelectInterop exposes a small static surface to give you access to the multi-selection.

```cs
public static class MultiSelect
{
    // Returns the number of items in the current selection
    public static int Count { get; }

    // Returns the items in the current selection
    public static IEnumerable<Item> Items { get; }

    // Executes an operation on each item in the selection, sequentially
    // Passing an ItemUiContext is optional as it will use ItemUiContext.Instance if needed
    // The second overload takes an async operation and returns a task representing the aggregate.
    public static void Apply(Action<Item> action, ItemUiContext context = null);
    public static Task Apply(Func<Item, Task> func, ItemUiContext context = null);
}
```
