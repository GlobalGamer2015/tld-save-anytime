using HarmonyLib;
using UnityEngine;
using Il2Cpp;
using System;
using MelonLoader;

namespace SaveAnytime
{
    [HarmonyPatch(typeof(Panel_PauseMenu), nameof(Panel_PauseMenu.ConfigureMenu))]
    internal class Panel_PauseMenu_ConfigureMenu
    {
        private static void Postfix(Panel_PauseMenu __instance)
        {
            try
            {
                BasicMenu basicMenu = __instance.m_BasicMenu;
                if (basicMenu == null)
                {
                    if (Settings.options.globalDebug) MelonLogger.Error("[save-anytime] BasicMenu is null");
                    return;
                }

                int itemIndex = basicMenu.m_ItemModelList.Count;

                basicMenu.AddItem(
                    "SaveAnytime",
                    0,
                    itemIndex,
                    "Save Game",
                    "Save your current game progress",
                    "",
                    new System.Action(OnSaveClicked),
                    Color.white,
                    Color.white
                );

                if (Settings.options.globalDebug) MelonLogger.Msg("[save-anytime] Save button added to pause menu");
            }
            catch (Exception ex)
            {
                if (Settings.options.globalDebug) MelonLogger.Error("[save-anytime] ConfigureMenu: " + ex);
            }
        }

        private static void OnSaveClicked()
        {
            try
            {
                Panel_PauseMenu pauseMenu = InterfaceManager.GetPanel<Panel_PauseMenu>();
                if (pauseMenu != null)
                {
                    pauseMenu.OnDone();
                }

                SaveAnytime.DoSave();
            }
            catch (Exception ex)
            {
                if (Settings.options.globalDebug) MelonLogger.Error("[save-anytime] OnSaveClicked: " + ex);
            }
        }
    }
}
