using StupidTemplate.Classes;
using StupidTemplate.Mods;
using static StupidTemplate.Settings;

namespace StupidTemplate.Menu
{
    internal class Buttons
    {
        public static ButtonInfo[][] buttons = new ButtonInfo[][]
        {
            new ButtonInfo[] { // Main Mods
                new ButtonInfo { buttonText = "Settings", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Opens the main settings page for the menu."},
                new ButtonInfo { buttonText = "Important", method =() => SettingsMods.Safety(), isTogglable = false, toolTip = "Opens the safety page for the menu."},
                new ButtonInfo { buttonText = "Room", method =() => SettingsMods.Room(), isTogglable = false, toolTip = "Opens the room page for the menu."},
                new ButtonInfo { buttonText = "Movement", method =() => SettingsMods.Movement(), isTogglable = false, toolTip = "Opens the movement page for the menu."},
                new ButtonInfo { buttonText = "Advantages", method =() => SettingsMods.Adv(), isTogglable = false, toolTip = "Opens the advantages page for the menu."},
                new ButtonInfo { buttonText = "VRRig", method =() => SettingsMods.Rig(), isTogglable = false, toolTip = "Opens the rig page for the menu."},
                new ButtonInfo { buttonText = "Overpowered", method =() => SettingsMods.OP(), isTogglable = false, toolTip = "Opens the Overpowered page for the menu."},
                new ButtonInfo { buttonText = "Misc", method =() => SettingsMods.Misc(), isTogglable = false, toolTip = "Opens the misc page for the menu."},
            },

            new ButtonInfo[] { // Settings
                new ButtonInfo { buttonText = "Return to Main", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns to the main page of the menu."},
                new ButtonInfo { buttonText = "Menu", method =() => SettingsMods.MenuSettings(), isTogglable = false, toolTip = "Opens the settings for the menu."},
            },

            new ButtonInfo[] { // Menu Settings
                new ButtonInfo { buttonText = "Return to Settings", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Returns to the main settings page for the menu."},
                new ButtonInfo { buttonText = "Right Hand", enableMethod =() => SettingsMods.RightHand(), disableMethod =() => SettingsMods.LeftHand(), toolTip = "Puts the menu on your right hand."},
                new ButtonInfo { buttonText = "Notifications", enableMethod =() => SettingsMods.EnableNotifications(), disableMethod =() => SettingsMods.DisableNotifications(), enabled = !disableNotifications, toolTip = "Toggles the notifications."},
                new ButtonInfo { buttonText = "FPS Counter", enableMethod =() => SettingsMods.EnableFPSCounter(), disableMethod =() => SettingsMods.DisableFPSCounter(), enabled = fpsCounter, toolTip = "Toggles the FPS counter."},
                new ButtonInfo { buttonText = "Disconnect Button", enableMethod =() => SettingsMods.EnableDisconnectButton(), disableMethod =() => SettingsMods.DisableDisconnectButton(), enabled = disconnectButton, toolTip = "Toggles the disconnect button."},
            },

            new ButtonInfo[] { // Movement Settings
                new ButtonInfo { buttonText = "Return to Settings", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Returns to the main settings page for the menu."},
            },

            new ButtonInfo[] { // Projectile Settings
                new ButtonInfo { buttonText = "Return to Settings", method =() => SettingsMods.MenuSettings(), isTogglable = false, toolTip = "Opens the settings for the menu."},
            },
            new ButtonInfo[] { // Important/Safety
                new ButtonInfo { buttonText = "Return to Main", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Opens the main page of the menu."},
            },
            new ButtonInfo[] { // Room
                new ButtonInfo { buttonText = "Return to Main", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Opens the main page of the menu."},
            },
            new ButtonInfo[] { // Movement
                 new ButtonInfo { buttonText = "God Speed", method =() => Movement.GodSpeed(), toolTip = "Makes you fast as shit." },
                new ButtonInfo { buttonText = "Fast Speed", method =() => Movement.FastSpeed(), toolTip = "Makes You Super Duper Fast Dudecicle." },
                new ButtonInfo { buttonText = "Mosa Speed", method =() => Movement.MosaSpeed(), toolTip = "Makes you kinda fast." },
                new ButtonInfo { buttonText = "SpeedBoost", method =() => Movement.SpeedBoost(), toolTip = "Makes bitchingly fast." },
                new ButtonInfo { buttonText = "Fly", method =() => Movement.Fly(), toolTip = "Fly with you right Primary." },
                new ButtonInfo { buttonText = "Platforms", method =() => Movement.Platforms(), toolTip = "Spawn platforms with your grips." },
            },
            new ButtonInfo[] { // Advantages
                new ButtonInfo { buttonText = "Return to Main", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Opens the main page of the menu."},
            },
            new ButtonInfo[] { // VRRig
                new ButtonInfo { buttonText = "Return to Main", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Opens the main page of the menu."},
            },
            new ButtonInfo[] { // Overpowered/Exploits
                new ButtonInfo { buttonText = "Return to Main", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Opens the main page of the menu."},
            },
            new ButtonInfo[] { // Fun/Misc
                new ButtonInfo { buttonText = "Return to Main", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Opens the main page of the menu."},
            },
        };
    }
}
