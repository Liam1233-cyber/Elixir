using Elixir.Mods.Categories;
using Elixir.Components;
using static Elixir.Management.Menu;
using static Elixir.Utilities.ButtonManager;
using static Elixir.Mods.Categories.Fun;
using static Elixir.Mods.Categories.Move;
using static Elixir.Mods.Categories.Playerr;
using static Elixir.Mods.Categories.Room;
using static Elixir.Mods.Categories.Settings;
using static Elixir.Mods.Categories.SherbertClass;
using static Elixir.Mods.Categories.Visuals;
using static Elixir.Mods.Categories.World;
using static Elixir.Utilities.Variables;
using PlayFab.ClientModels;
using Elixir.Mods;

namespace Elixir.Management
{
    public class Buttons
    {
        public static void CreateButtons()
        {
            categories.Add(new Category("Settings", new Module[] {
                new Module() { Title = "Save Preferences", Tooltip = "Saves your current settings.", IsToggleable = false, Action = () => SavePrefs() },
                new Module() { Title = "Loads Preferences", Tooltip = "Loads your preferences.", IsToggleable = false, Action = () => LoadPrefs() },
                new Module() { Title = "Disable All Mods", Tooltip = "Disables All The Mods On The Menu.", IsToggleable = false, Action = () => DisableAllMods() },
                new Module() { Title = "Right Handed Menu", Tooltip = "Toggles what hand the menu is on.", IsToggleable = true, Toggled = false, Action = () => MenuHand(true), DisableAction = () => MenuHand(false) },
                new Module() { Title = "Change Page Mode", Tooltip = "Current Setting: Page Buttons.", IsToggleable = false, Toggled = false, Action = () => PagesChange() },
                new Module() { Title = "Toggle Tooltips", Tooltip = "Toggles when tooltips should show.", IsToggleable = true, Toggled = true, Action = () => ToggleTips(true), DisableAction = () => ToggleTips(false) },
                new Module() { Title = "Toggle Disconnect Button", Tooltip = "Shows or hides the disconnect button.", IsToggleable = true, Toggled = true, Action = () => ToggleDisconnect(true), DisableAction = () => ToggleDisconnect(false) },
                new Module() { Title = "Toggle Square Menu", Tooltip = "Toggles if the menu is a square.", IsToggleable = true, Toggled = false, Action = () => RoundedMenu(true), DisableAction = () => RoundedMenu(false) },
                new Module() { Title = "Toggle Version Counter", Tooltip = "Shows or hides the on-screen version counter.", IsToggleable = true, Toggled = true, Action = () => ToggleVCounter(true), DisableAction = () => ToggleVCounter(false) },
                new Module() { Title = "Sort Buttons Alphabetically", Tooltip = "Sorts buttons in alphabetical order when enabled.", IsToggleable = true, Toggled = false, Action = () => Alphabet(true), DisableAction = () => Alphabet(false) },
                new Module() { Title = "Visualize Antireport", Tooltip = "Displays a visual indicator for anti-report features.", IsToggleable = true, Toggled = false, Action = () => VisReport(true), DisableAction = () => VisReport(false) },
                new Module() { Title = "Change Anti Report Mode", Tooltip = "Current Setting: Disconnect", IsToggleable = false, Toggled = false, Action = () => ReportChange() },
                new Module() { Title = "Change ESP Color", Tooltip = "Current Setting: Infection", IsToggleable = false, Action = () => ESPChange() },
                new Module() { Title = "Change Tracer Position", Tooltip = "Current Setting: Right Hand", IsToggleable = false, Action = () => TracerPos() },
                new Module() { Title = "Change Fly Speed", Tooltip = "Current Setting: Normal", IsToggleable = false, Action = () => FlySpeed() },
                new Module() { Title = "Change Speed Boost", Tooltip = "Current Setting: Normal", IsToggleable = false, Action = () => SpeedSpeed() },
                new Module() { Title = "Change Gun Type", Tooltip = "Current Setting: Ball + Line", IsToggleable = false, Action = () => GunChange() },
            }));

            categories.Insert(1, new Category("Enabled Mods", new Module[] { }));
            categories.Insert(2, new Category("Players", new Module[] { }));

            categories.Add(new Category("Room", new Module[] {
                new Module() { Title = "Quit Game", Tooltip = "Exits the current game and returns to the main menu.", IsToggleable = true, Action = () => QuitGTAG() },
                new Module() { Title = "Join Random", Tooltip = "Attempts to join a random public room.", IsToggleable = false, Action = () => JoinRandomPublic() },
                new Module() { Title = "Disconnect", Tooltip = "Disconnects you from the current server session.", IsToggleable = false, Action = () => Disconnect() },
                new Module() { Title = "Reconnect", Tooltip = "Disconnects you from the current server then reconnects you", IsToggleable = false, Action = () => Reconnect() },
                new Module() { Title = "Primary Disconnect", Tooltip = "Performs the primary disconnect routine.", IsToggleable = true, Action = () => PrimaryDisconnect() },
                new Module() { Title = "Disable Network Triggers", Tooltip = "Turns off network-triggered behaviors.", IsToggleable = false, Action = () => DisableNetworkTriggers() },
                new Module() { Title = "Enable Network Triggers", Tooltip = "Turns on network-triggered behaviors.", IsToggleable = false, Action = () => EnableNetworkTriggers() },
                new Module() { Title = "Connect To US Servers", Tooltip = "Forces connection to the US server cluster.", IsToggleable = false, Action = () => Servers("us") },
                new Module() { Title = "Connect To USW Servers", Tooltip = "Forces connection to the US West server cluster.", IsToggleable = false, Action = () => Servers("usw") },
                new Module() { Title = "Connect To EU Servers", Tooltip = "Forces connection to the EU server cluster.", IsToggleable = false, Action = () => Servers("eu") },
                new Module() { Title = "Join Menu Code", Tooltip = "Joins the room with the menu's custom code.", IsToggleable = false, Action = () => JoinRoom("$ELIXIR$") },
                new Module() { Title = "Join Code MODS", Tooltip = "Joins the room using code 'MODS'.", IsToggleable = false, Action = () => JoinRoom("MODS") },
                new Module() { Title = "Join Code PBBV", Tooltip = "Joins the room using code 'PBBV'.", IsToggleable = false, Action = () => JoinRoom("PBBV") },
                new Module() { Title = "Join Code DAISY09", Tooltip = "Joins the room using code 'DAISY09'.", IsToggleable = false, Action = () => JoinRoom("DAISY09") },
                new Module() { Title = "Mute Gun", Tooltip = "Mutes sounds originating from guns.", IsToggleable = true, Action = () => MuteGun() },
                new Module() { Title = "Mute Everyone", Tooltip = "Mutes all other players in the room.", IsToggleable = false, Action = () => MuteAll() },
                new Module() { Title = "Report Gun", Tooltip = "Sends a report for the current gun (if applicable).", IsToggleable = true, Action = () => ReportGun() },
                new Module() { Title = "Report Everyone", Tooltip = "Sends a report for all players in the room.", IsToggleable = false, Action = () => ReportAll() },
                new Module() { Title = "Copy Self ID", Tooltip = "Copies your player ID to the clipboard.", IsToggleable = false, Action = () => CopySelfID() },
                new Module() { Title = "Copy ID Gun", Tooltip = "Copies the current gun's ID to the clipboard.", IsToggleable = true, Action = () => CopyIDGun() },
                new Module() { Title = "Anti Report", Tooltip = "Activates basic anti-report protections.", IsToggleable = true,Toggled = true, Action = () => AntiReport() },
                new Module() { Title = "Strict Anti Report", Tooltip = "Enables stricter anti-report behavior.", IsToggleable = true, Action = () => StrictAntiReport() },
            }));

            categories.Add(new Category("Movement", new Module[] {
                new Module() { Title = "Platforms [G]", Tooltip = "Creates solid platforms beneath your hands while gripping.", IsToggleable = true, Action = () => Platforms(false, false) },
                new Module() { Title = "Invis Platforms [G]", Tooltip = "Creates invisible grip platforms for stealth movement.", IsToggleable = true, Action = () => Platforms(true, false) },
                new Module() { Title = "Plank Platforms", Tooltip = "Spawns wide plank-like platforms to stand or walk on.", IsToggleable = true, Action = () => Platforms(false, true) },
                new Module() { Title = "Force Tag Freeze", Tooltip = "Forces tag freeze effects on nearby targets.", IsToggleable = false, Action = () => TagFreeze(true) },
                new Module() { Title = "No Tag Freeze", Tooltip = "Prevents your character from being frozen when tagged.", IsToggleable = true, Action = () => TagFreeze(false) },
                new Module() { Title = "Slippery Walk", Tooltip = "Makes everything slippery.", IsToggleable = true, Action = () => Slippyyyyyyy(1), DisableAction = () => Slippyyyyyyy(-1) },
                new Module() { Title = "No Slip", Tooltip = "Makes everything slippery.", IsToggleable = true, Action = () => Slippyyyyyyy(-1) },
                new Module() { Title = "NoClip [T]", Tooltip = "Lets you move through objects freely while active.", IsToggleable = true, Action = () => Noclip() },
                new Module() { Title = "Speed Boost", Tooltip = "Boosts your movement speed for faster traversal.", IsToggleable = true, Action = () => Speedboost() },
                new Module() { Title = "Grip Speed Boost [G]", Tooltip = "Hold grip to activate a short speed boost.", IsToggleable = true, Action = () => GSpeedboost() },
                new Module() { Title = "Dash [P]", Tooltip = "Performs a short forward dash when triggered.", IsToggleable = true, Action = () => DashJump(true) },
                new Module() { Title = "Fling [P]", Tooltip = "Launches you forward with a powerful fling motion.", IsToggleable = true, Action = () => DashJump(false) },
                new Module() { Title = "Velocity Jump [W?]", Tooltip = "Increases jump velocity for higher leaps.", IsToggleable = true, Action = () => Velocity(-1.7f), DisableAction = () => Velocity(default) },
                new Module() { Title = "Fly [P]", Tooltip = "Lets you fly freely around the map using trigger.", IsToggleable = true, Action = () => Fly() },
                new Module() { Title = "Trigger Fly [T]", Tooltip = "Fly using trigger activation only.", IsToggleable = true, Action = () => TriggerFly() },
                new Module() { Title = "Super Monke [P]", Tooltip = "Enables powerful super-jump and enhanced agility.", IsToggleable = true, Action = () => SuperMonke() },
                new Module() { Title = "Hand Fly [P]", Tooltip = "Control flight by moving your hands through the air.", IsToggleable = true, Action = () => HandFly() },
                new Module() { Title = "Slingshot Fly [T]", Tooltip = "Fly with slingshot-style physics using trigger.", IsToggleable = true, Action = () => SlingshotFly() },
                new Module() { Title = "Velocity Fly [P]", Tooltip = "Fly with slingshot-style physics using trigger.", IsToggleable = true, Action = () => VelocityFly() },
                new Module() { Title = "Iron Monke [G]", Tooltip = "Gain extra weight and strong gravity when gripping.", IsToggleable = true, Action = () => IronMonkey() },
                new Module() { Title = "Forward & Backward [T]", Tooltip = "Allows directional control forward/backward with trigger.", IsToggleable = true, Action = () => Carmonkey() },
                new Module() { Title = "Up & Down [T]", Tooltip = "Move vertically using trigger input.", IsToggleable = true, Action = () => UpAndDown() },
                new Module() { Title = "WASD [PC]", Tooltip = "Move your character using keyboard WASD controls.", IsToggleable = true, Action = () => WASDFly() },
                new Module() { Title = "Joystick Fly", Tooltip = "Fly using joystick movement controls.", IsToggleable = true, Action = () => DroneFly() },
                new Module() { Title = "No Gravity", Tooltip = "Removes gravity effect from your player.", IsToggleable = true, Action = () => NoGravity() },
                new Module() { Title = "Moon Walk", Tooltip = "Simulates moon-like low gravity movement.", IsToggleable = true, Action = () => MoonWalk() },
                new Module() { Title = "Jupiter Walk", Tooltip = "Simulates heavy gravity like on Jupiter.", IsToggleable = true, Action = () => JupiterWalk() },
                new Module() { Title = "TP Gun", Tooltip = "Teleports you to where your gun projectile lands.", IsToggleable = true, Action = () => TPGun() },
                new Module() { Title = "TP To Player Gun", Tooltip = "Teleports you directly to another player using gun aim.", IsToggleable = true, Action = () => TPPlayerGun() },
                new Module() { Title = "Hover Gun", Tooltip = "Allows your gun to hover in midair.", IsToggleable = true, Action = () => HoverGun() },
                new Module() { Title = "Check Point [RG, RT, A]", Tooltip = "Sets or returns to a saved checkpoint position.", IsToggleable = true, Action = () => Checkpoint() },
                new Module() { Title = "Swim Everywhere", Tooltip = "Swim anywhere you go.", IsToggleable = true, Action = () => Swimminger(true), DisableAction = () => Swimminger(false) },
            }));

            categories.Add(new Category("Player", new Module[] {
                new Module() { Title = "Long Arms", Tooltip = "Extends your arms slightly for extra reach.", IsToggleable = true, Action = () => LongArms(1.15f), DisableAction = () => FixBody() },
                new Module() { Title = "Very Long Arms", Tooltip = "Greatly extends arm length for exaggerated reach.", IsToggleable = true, Action = () => LongArms(1.6f), DisableAction = () => FixBody() },
                new Module() { Title = "EXTREME Long Arms", Tooltip = "Extremely long arms for extreme reach visuals.", IsToggleable = true, Action = () => LongArms(2.2f), DisableAction = () => FixBody() },
                new Module() { Title = "Short Arms", Tooltip = "Shrinks your arms to a smaller size.", IsToggleable = true, Action = () => LongArms(0.75f), DisableAction = () => FixBody() },
                new Module() { Title = "Custom Arms [T]", Tooltip = "Shrinks your arms to a smaller size.", IsToggleable = true, Action = () => CustomArms(), DisableAction = () => FixBody() },
                //new Module() { title = "Size Changer [T]", tooltip = "Shrinks your arms to a smaller size.", isToggleable = true, action = () => SizeChanger(), disableAction = () => FixBody() },
                new Module() { Title = "Upsidedown Head", Tooltip = "Flips your head model upside down.", IsToggleable = true, Action = () => UpsidedownHead(), DisableAction = () => FixHead() },
                new Module() { Title = "Backwards Head", Tooltip = "Rotates your head to face behind you.", IsToggleable = true, Action = () => BackwardsHead(), DisableAction = () => FixHead() },
                new Module() { Title = "Snap Neck", Tooltip = "Applies a neck-snapping animation effect.", IsToggleable = true, Action = () => SnapNeck(), DisableAction = () => FixHead() },
                new Module() { Title = "Invis Monke [P]", Tooltip = "Makes your player invisible to others.", IsToggleable = true, Action = () => InvisibleMonke() },
                new Module() { Title = "Ghost Monke [P]", Tooltip = "Gives your player a ghost-like appearance.", IsToggleable = true, Action = () => GhostMonke() },
                new Module() { Title = "Head Spin X", Tooltip = "Rotates your head continuously around the X axis.", IsToggleable = true, Action = () => HeadSpinx(), DisableAction = () => FixHead() },
                new Module() { Title = "Head Spin Y", Tooltip = "Rotates your head continuously around the Y axis.", IsToggleable = true, Action = () => HeadSpiny(), DisableAction = () => FixHead() },
                new Module() { Title = "Head Spin Z", Tooltip = "Rotates your head continuously around the Z axis.", IsToggleable = true, Action = () => HeadSpinx(), DisableAction = () => FixHead() },
                new Module() { Title = "Freeze Rig [T]", Tooltip = "Freezes your body rig in its current position.", IsToggleable = true, Action = () => FreezeRig() },
                new Module() { Title = "Spin [G]", Tooltip = "Spins your character model around continuously.", IsToggleable = true, Action = () => Spin() },
                new Module() { Title = "Ascend [G]", Tooltip = "Slowly raises your player upward through the air.", IsToggleable = true, Action = () => Ascend() },
                new Module() { Title = "T Pose [G]", Tooltip = "Puts your avatar into a static T-pose.", IsToggleable = true, Action = () => Tpose() },
                new Module() { Title = "Helicopter [G]", Tooltip = "Spins your body rapidly like a helicopter.", IsToggleable = true, Action = () => Helicopter() },
                new Module() { Title = "Fake Lag [G]", Tooltip = "Simulates lag by freezing and resuming motion randomly.", IsToggleable = true, Action = () => FakeLag() },
                new Module() { Title = "Grab Rig [G]", Tooltip = "Allows grabbing and pulling on your rig manually.", IsToggleable = true, Action = () => GrabRig() },
                new Module() { Title = "Spaz Rig", Tooltip = "Applies random spaz-like movements to your rig.", IsToggleable = true, Action = () => Spaz() },
                new Module() { Title = "Spaz Hands", Tooltip = "Causes your hands to twitch erratically.", IsToggleable = true, Action = () => SpazHands() },
                new Module() { Title = "Annoy Player Gun", Tooltip = "Targets another player with an annoying effect gun.", IsToggleable = true, Action = () => AnnoyPlayerGun() },
                new Module() { Title = "Annoy Self [G]", Tooltip = "Applies random annoying effects to yourself.", IsToggleable = true, Action = () => AnnoySelf() },
                new Module() { Title = "Orbit Player Gun", Tooltip = "Makes a gun orbit around another player.", IsToggleable = true, Action = () => OrbitPGun() },
                new Module() { Title = "Orbit Gun", Tooltip = "Makes your gun spin in an orbital path.", IsToggleable = true, Action = () => OrbitGun() },
                new Module() { Title = "Orbit Self [G]", Tooltip = "Rotates your player around an invisible axis.", IsToggleable = true, Action = () => OrbitSelf() },
                new Module() { Title = "Bees [G]", Tooltip = "Spawns bees that follow or interact with players.", IsToggleable = true, Action = () => Bees() },
                new Module() { Title = "Fast Bees [G]", Tooltip = "Spawns faster-moving bees for chaos.", IsToggleable = true, Action = () => FBees() },
                new Module() { Title = "Chase Gun", Tooltip = "Makes a gun chase players automatically.", IsToggleable = true, Action = () => ChaseGun() },
                new Module() { Title = "Rig Gun", Tooltip = "Attaches a gun to the player's rig structure.", IsToggleable = true, Action = () => RigGun() },
                new Module() { Title = "Grab Your Rig Gun", Tooltip = "Lets you grab your rig's attached gun.", IsToggleable = true, Action = () => GrabGun() },
                new Module() { Title = "Backshots Gun", Tooltip = "Special gun effect that fires backward shots.", IsToggleable = true, Action = () => SexGun() },
                new Module() { Title = "Head Gun", Tooltip = "Attaches a gun to your head model.", IsToggleable = true, Action = () => HeadGun() },
                new Module() { Title = "Get Head Gun", Tooltip = "Gives you a gun that attaches to your head.", IsToggleable = true, Action = () => GetHeadGun() },
                new Module() { Title = "Tag Gun", Tooltip = "Shoots tagging projectiles instead of normal shots.", IsToggleable = true, Action = () => TagGun() },
                new Module() { Title = "Tag Aura [G]", Tooltip = "Creates an aura that tags nearby players when gripping.", IsToggleable = true, Action = () => TagAura() },
                new Module() { Title = "Tag All", Tooltip = "Tags all players instantly when triggered.", IsToggleable = false, Action = () => TagAll() },
                new Module() { Title = "Tag Self [T]", Tooltip = "Tags yourself for quick testing.", IsToggleable = true, Action = () => TagSelf() },
                new Module() { Title = "Max Quest Score", Tooltip = "Sets your quest score to a maxed-out value.", IsToggleable = false, Action = () => QuestScore(99999) },
                new Module() { Title = "69420 Quest Score", Tooltip = "Sets your quest score to a funny custom value.", IsToggleable = false, Action = () => QuestScore(69420) },
            }));

            categories.Add(new Category("Visuals", new Module[] {
                new Module() { Title = "Chams", Tooltip = "Highlights players and objects with colored materials.", IsToggleable = true, Action = () => ESP(), DisableAction = () => DisableESP() },
                new Module() { Title = "Tracers", Tooltip = "Draws visible lines between you and other players.", IsToggleable = true, Action = () => Tracers() },
                new Module() { Title = "Beacons", Tooltip = "Displays beacon markers over key targets.", IsToggleable = true, Action = () => Beacons() },
                new Module() { Title = "2D Box ESP", Tooltip = "Shows 2D boxes around players for easy identification.", IsToggleable = true, Action = () => BoxESP(false) },
                new Module() { Title = "3D Box ESP", Tooltip = "Shows 3D bounding boxes around players.", IsToggleable = true, Action = () => BoxESP(true) },
                new Module() { Title = "2D Wireframe ESP", Tooltip = "Displays entities as 3D wireframes for visibility.", IsToggleable = true, Action = () => Wireframe(false) },
                new Module() { Title = "3D Wireframe ESP", Tooltip = "Alternative wireframe visualization mode.", IsToggleable = true, Action = () => Wireframe(true) },
                new Module() { Title = "CSGO ESP", Tooltip = "Activates a CSGO-style enemy highlight system.", IsToggleable = true, Action = () => CSGO() },
                new Module() { Title = "Sphere ESP", Tooltip = "Draws spheres around visible entities.", IsToggleable = true, Action = () => BallESP() },
                new Module() { Title = "Bug ESP", Tooltip = "Shows ESP outlines for bug entities.", IsToggleable = true, Action = () => EntityESP(false) },
                new Module() { Title = "Bat ESP", Tooltip = "Shows ESP outlines for bat entities.", IsToggleable = true, Action = () => EntityESP(true) },
                new Module() { Title = "Distance ESP", Tooltip = "Displays distance information beside each tracked target.", IsToggleable = true, Action = () => DistanceESP() },
                new Module() { Title = "Nametags", Tooltip = "Shows floating nametags above players’ heads.", IsToggleable = true, Action = () => Nametags() },
                new Module() { Title = "Elixr User Nametags", Tooltip = "Shows floating nametags above players’ heads.", IsToggleable = true, Action = () => MenuNametags() },
                new Module() { Title = "Advanced Nametags", Tooltip = "Adds extra information (like ping) to nametags.", IsToggleable = true, Action = () => AdvNametags() },
                new Module() { Title = "VR Info Display", Tooltip = "Displays VR performance or device info overlay.", IsToggleable = true, Action = () => InfoDisplay() },
                new Module() { Title = "Snake ESP", Tooltip = "Renders a moving snake trail behind players.", IsToggleable = true, Action = () => SnakeESP() },
                new Module() { Title = "Skeleton ESP", Tooltip = "Draws skeletal outlines for player avatars.", IsToggleable = true, Action = () => EnableSkeleton(), DisableAction = () => DisableSkeleton() },
                new Module() { Title = "Ignore Gun [CS]", Tooltip = "Prevents ESP from highlighting held guns.", IsToggleable = true, Action = () => Ignore() },
            }));

            categories.Add(new Category("Entity Mods", new Module[] {
                new Module() { Title = "Grab Bug [G]", Tooltip = "Allows grabbing and tossing bug entities.", IsToggleable = true, Action = () => GrabBug() },
                new Module() { Title = "Bug Gun", Tooltip = "Spawns a gun that fires bug projectiles.", IsToggleable = true, Action = () => BugGun() },
                new Module() { Title = "Snipe Bug [G]", Tooltip = "Lets you aim and shoot long-range bug attacks.", IsToggleable = true, Action = () => SnipeBug() },
                new Module() { Title = "Bug Halo", Tooltip = "Creates a rotating halo of bugs around you.", IsToggleable = true, Action = () => BugHalo() },
                new Module() { Title = "Grab Bat [G]", Tooltip = "Lets you grab and throw bat entities.", IsToggleable = true, Action = () => GrabBat() },
                new Module() { Title = "Bat Gun", Tooltip = "Spawns a gun that fires bats instead of bullets.", IsToggleable = true, Action = () => BatGun() },
                new Module() { Title = "Snipe Bat [G]", Tooltip = "Enables long-range bat attacks using your gun.", IsToggleable = true, Action = () => SnipeBat() },
                new Module() { Title = "Bat Halo", Tooltip = "Creates a halo of bats orbiting your player.", IsToggleable = true, Action = () => BatHalo() },
            }));

            categories.Add(new Category("Sherbert Mods", new Module[] {
                new Module() { Title = "Sherbert", Tooltip = "Summons or dismisses the Sherbert companion.", IsToggleable = true, Action = SherbertFollow, DisableAction = StopSherbertFollow },
                new Module() { Title = "Throwable Sherbert [G]", Tooltip = "Spawns a Sherbert which you can throw around.", IsToggleable = true, Action = () => Sherbert() },
                new Module() { Title = "Sherbert Launcher [G]", Tooltip = "Launches Sherbert out of your hand.", IsToggleable = true, Action = () => LaunchSherbert() },
                new Module() { Title = "Killer Sherbert", Tooltip = "If Sherbert touches you, you die.", IsToggleable = true, Action = () => SherbertKiller(), DisableAction = StopSherbertFollow },
                new Module() { Title = "Kill Sherbert", Tooltip = "Kills Sherbert.", IsToggleable = false, Action = () => KillSherbert() },
            })); 

            categories.Add(new Category("Splash Mods", new Module[] {
                new Module() { Title = "Splash Hands [G]", Tooltip = "Creates water splash effects from your hands.", IsToggleable = true, Action = () => SplashHands() },
                new Module() { Title = "Splash Gun", Tooltip = "Spawns a gun that shoots splash effects.", IsToggleable = true, Action = () => SplashGun() },
                new Module() { Title = "Splash Aura [G]", Tooltip = "Creates a watery aura effect around you.", IsToggleable = true, Action = () => SplashAura() },
                new Module() { Title = "Give Splash Gun", Tooltip = "Gives you a splash gun to use.", IsToggleable = true, Action = () => GiveSplash() },
                new Module() { Title = "Schitzo Gun V1", Tooltip = "Activates Schitzo Gun variant 1 with chaotic visuals.", IsToggleable = true, Action = () => SchitzoV1() },
                new Module() { Title = "Schitzo Gun V2", Tooltip = "Activates Schitzo Gun variant 2 (enhanced version).", IsToggleable = true, Action = () => SchitzoV2() },
            }));

            categories.Add(new Category("CS Mods", new Module[] {
                new Module() { Title = "Draw (CS)", Tooltip = "Draws orb patterns around you.", IsToggleable = true, Action = () => Draw() },
                new Module() { Title = "Orb Spam", Tooltip = "Rapidly spawns multiple orbs in the air.", IsToggleable = true, Action = () => GravDraw() },
                new Module() { Title = "Orb Launcher", Tooltip = "Launches orbs repeatedly from your gun.", IsToggleable = true, Action = () => Spam1() },
                new Module() { Title = "Tracer Orb Launcher", Tooltip = "Fires tracer-style orbs that leave glowing trails.", IsToggleable = true, Action = () => Spam2() },
                new Module() { Title = "No Grav Orb Launcher", Tooltip = "Spawns orbs that float weightlessly.", IsToggleable = true, Action = () => Spam3() },
                new Module() { Title = "Big Orb Spam", Tooltip = "Creates oversized orbs that move slowly.", IsToggleable = true, Action = () => BigSpam() },
                new Module() { Title = "Spaz Orb", Tooltip = "Spawns orbs with erratic spaz-like motion.", IsToggleable = true, Action = () => SpazOrb() },
                new Module() { Title = "Gun Orb", Tooltip = "Shoots orbs directly from your gun.", IsToggleable = true, Action = () => OrbGun() },
                new Module() { Title = "Big Gun Orb", Tooltip = "Shoots large orbs from your gun.", IsToggleable = true, Action = () => OrbGun1() },
                new Module() { Title = "Orb Rain", Tooltip = "Causes orbs to rain down from above.", IsToggleable = true, Action = () => OrbRain() },
                new Module() { Title = "Orb Rain Trace", Tooltip = "Creates tracer lines for raining orbs.", IsToggleable = true, Action = () => OrbRain1() },
            }));

            categories.Add(new Category("World", new Module[] {
                new Module() { Title = "Stump Text", Tooltip = "Toggles special 'stump' text in the world.", IsToggleable = true, Toggled = true, Action = () => Stumpy(), DisableAction = () => STUMPY() },
                new Module() { Title = "Unlock Comp", Tooltip = "Unlocks world-based components or content.", IsToggleable = true, Action = () => UnlockComp() },
                new Module() { Title = "Enable I Lava You Update", Tooltip = "Enables the 'I Lava You' world update.", IsToggleable = true, Action = () => ToggleILavaYou(true), DisableAction = () => ToggleILavaYou(true) },
                new Module() { Title = "Enable Rain", Tooltip = "Toggles rain weather effects in the world.", IsToggleable = true, Action = () => Rain(), DisableAction = () => Rain1() },
                new Module() { Title = "Enable Snow", Tooltip = "Toggles snow weather effects in forest.", IsToggleable = true, Action = () => ToggleSnow(true), DisableAction = () => ToggleSnow(false) },
                new Module() { Title = "Change Time Night", Tooltip = "Sets world time to night.", IsToggleable = false, Action = () => NightTimeMod() },
                new Module() { Title = "Change Time Day", Tooltip = "Sets world time to day.", IsToggleable = false, Action = () => idkTimeMod() },
                new Module() { Title = "Enable Shadows", Tooltip = "Enables or disables world shadow rendering.", IsToggleable = true, Action = () => Shadows(true), DisableAction = () => Shadows(false) },
            }));

            categories.Add(new Category("Paintbrawl Mods", new Module[] {
                new Module() { Title = "PB Kill All", Tooltip = "", IsToggleable = false, Action = () => Potentially_OP.PBKillAll() },
                new Module() { Title = "PB Kill Gun", Tooltip = "", IsToggleable = true, Action = () => Potentially_OP.PBKillGun() },
                new Module() { Title = "PB Revive All", Tooltip = "", IsToggleable = false, Action = () => Potentially_OP.PBRevAll() },
                new Module() { Title = "PB Revive Gun", Tooltip = "", IsToggleable = true, Action = () => Potentially_OP.PBRevGun() },
                new Module() { Title = "PB Infinite Lives", Tooltip = "", IsToggleable = true, Action = () => Potentially_OP.PBInfLives(true), DisableAction = () => Potentially_OP.PBInfLives(false) },
                new Module() { Title = "PB Give Infinite Lives", Tooltip = "", IsToggleable = true, Action = () => Potentially_OP.PBGiveInfLives() },
                new Module() { Title = "PB Balloon Spam All", Tooltip = "", IsToggleable = true, Action = () => Potentially_OP.PBSpamBalloons() },
                new Module() { Title = "PB Restart Game", Tooltip = "", IsToggleable = false, Action = () => Potentially_OP.PBRestart() },
            }));

            categories.Add(new Category("Credits", new Module[] {
                new Module() { Title = "HZM - Owner/Main Dev", Tooltip = "", IsToggleable = false, Action = () => Placeholder() },
                new Module() { Title = "Cha554 - Mod Contributer", Tooltip = "", IsToggleable = false, Action = () => Placeholder() },
                new Module() { Title = "Cheemz - Mod Contributer", Tooltip = "", IsToggleable = false, Action = () => Placeholder() },
                new Module() { Title = "GLXY - Temp Contributer", Tooltip = "", IsToggleable = false, Action = () => Placeholder() },
                new Module() { Title = "Fwog - Temp Contributer", Tooltip = "", IsToggleable = false, Action = () => Placeholder() },
                new Module() { Title = "Join The Discord", Tooltip = "", IsToggleable = false, Action = () => Discord() },
            }));
        }
    }
}
