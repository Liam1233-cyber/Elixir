using System.Collections.Generic;
using static Elixir.Management.Menu;
using static Elixir.Utilities.Variables;
using static Elixir.Mods.Categories.Room;
using static Elixir.Mods.Categories.Playerr;
using Elixir.Components;

namespace Elixir.Utilities
{
    internal class ButtonManager
    {
        private static VRRig targetedPlayer = null;
        static Module[] GetPlayers()
        {
            var mods = new List<Module>();
            var modsHash = new HashSet<string>();

            foreach (VRRig vrrig in GorillaParent.instance.vrrigs)
            {
                if (vrrig == GorillaTagger.Instance.offlineVRRig)
                    continue;

                string modName = vrrig.OwningNetPlayer.NickName;
                if (modsHash.Contains(modName))
                    continue;

                modsHash.Add(modName);

                var rig = vrrig;

                mods.Add(new Module()
                {
                    Title = rig.OwningNetPlayer.NickName,
                    Tooltip = "Click to view player options",
                    IsToggleable = false,
                    Toggled = false,
                    Action = () =>
                    {
                        targetedPlayer = rig;
                    },
                });
            }

            if (mods.Count == 0)
            {
                mods.Add(new Module()
                {
                    Title = "Not Connected To A Room",
                    Tooltip = "",
                    IsToggleable = false,
                    Action = () => { }
                });
            }
            return mods.ToArray();
        }

        static Module[] CreatePlayerButtons(VRRig rig)
        {
            var mods = new List<Module>();
            var modsHash = new HashSet<string>();
            string modName = rig.OwningNetPlayer.NickName;
            if (!modsHash.Contains(modName))
            {
                modsHash.Add(modName);

                mods.Add(new Module()
                {
                    Title = "< Back To Players",
                    Tooltip = "Return to the players list",
                    IsToggleable = false,
                    Action = () =>
                    {
                        targetedPlayer = null;
                    },
                });

                mods.Add(new Module()
                {
                    Title = "Targeted Player: " + rig.OwningNetPlayer.NickName,
                    Tooltip = "",
                    IsToggleable = false,
                    Action = () => { },
                });

                mods.Add(new Module()
                {
                    Title = "Is Master: " + rig.OwningNetPlayer.IsMasterClient,
                    Tooltip = "",
                    IsToggleable = false,
                    Action = () => { },
                });

                mods.Add(new Module()
                {
                    Title = "Tag " + rig.OwningNetPlayer.NickName,
                    Tooltip = "Currently Tagged: " + RigIsInfected(rig),
                    IsToggleable = false,
                    Action = () => { TagPlayer(rig); },
                });

                mods.Add(new Module()
                {
                    Title = "Mute " + rig.OwningNetPlayer.NickName,
                    Tooltip = "Mute this player",
                    IsToggleable = false,
                    Action = () => { MutePlayer(rig); },
                });

                mods.Add(new Module()
                {
                    Title = "Report " + rig.OwningNetPlayer.NickName,
                    Tooltip = "Report this player",
                    IsToggleable = false,
                    Action = () => { ReportPlayer(rig); },
                });
            }
            return mods.ToArray();
        }

        static Module[] GetEnabledMods()
        {
            var mods = new List<Module>();
            var modsHash = new HashSet<string>();

            foreach (var category in categories)
            {
                if (category == null || category.buttons == null || category.name == "Enabled Mods") continue;

                foreach (var mod in category.buttons)
                {
                    if (mod == null || !mod.IsToggleable || !mod.Toggled) continue;

                    string modName = mod.Title;

                    if (!modsHash.Contains(modName))
                    {
                        modsHash.Add(modName);

                        var ogMod = mod;
                        var ogCategory = category.name;

                        mods.Add(new Module()
                        {
                            Title = mod.Title,
                            Tooltip = $"Located in [{ogCategory}]",
                            IsToggleable = true,
                            Toggled = true,
                            Action = () => { ogMod.Toggled = true; ogMod.Action?.Invoke(); },
                            DisableAction = () => { ogMod.Toggled = false; ogMod.DisableAction?.Invoke(); }
                        });
                    }
                }
            }

            if (mods.Count == 0)
            {
                mods.Add(new Module()
                {
                    Title = "No Mods Enabled",
                    Tooltip = "",
                    IsToggleable = false,
                    Action = () => { }
                });
            }

            return mods.ToArray();
        }

        public static Module GetButton(string title)
        {
            foreach (var category in categories)
            {
                foreach (var button in category.buttons)
                {
                    if (button.Title.Contains(title))
                    {
                        return button;
                    }
                }
            }
            return null;
        }

        public static Module GetAllButtons()
        {
            foreach (var category in categories)
            {
                foreach (var button in category.buttons)
                {
                    return button;
                }
            }
            return null;
        }

        public static void RefreshCategory()
        {
            var enabledMods = categories.Find(c => c.name == "Enabled Mods");
            var players = categories.Find(c => c.name == "Players");

            if (enabledMods != null)
            {
                enabledMods.buttons = GetEnabledMods();
            }
            if (players != null)
            {
                if (targetedPlayer != null)
                {
                    players.buttons = CreatePlayerButtons(targetedPlayer);
                }
                else
                {
                    players.buttons = GetPlayers();
                }
            }
        }

        public static void DisableAllMods()
        {
            foreach (var category in categories)
            {
                foreach (var mod in category.buttons)
                {
                    if (mod == null || !mod.IsToggleable || !mod.Toggled) continue;

                    mod.Toggled = false;
                    mod.DisableAction?.Invoke();
                }
            }
        }

    }
}