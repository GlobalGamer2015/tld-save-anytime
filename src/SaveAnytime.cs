using System;
using System.Reflection;
using UnityEngine;
using MelonLoader;
using Il2Cpp;

namespace SaveAnytime
{
    class SaveAnytime : MelonMod
    {
        public static bool isSaving = false;

        public override void OnInitializeMelon()
        {
            try
            {
                Debug.Log("[save-anytime] Version " + Assembly.GetExecutingAssembly().GetName().Version);

                Settings.OnLoad();

                MelonLogger.Msg("[save-anytime] SaveAnytime initialized");
            }
            catch (Exception ex)
            {
                if (Settings.options.globalDebug) MelonLogger.Error("[save-anytime] OnInitializeMelon: " + ex);
            }
        }

        public static void DoSave()
        {
            try
            {
                if (isSaving)
                {
                    MelonLogger.Warning("[save-anytime] Save already in progress, skipping");
                    return;
                }

                if (GameManager.m_ActiveScene == null || GameManager.m_ActiveScene == "MainMenu" || GameManager.m_ActiveScene == "Boot" || GameManager.m_ActiveScene == "Empty")
                {
                    MelonLogger.Warning("[save-anytime] Cannot save outside of gameplay");
                    return;
                }

                isSaving = true;

                MelonLogger.Msg("[save-anytime] Saving game...");

                GameManager.SaveGameAndDisplayHUDMessage();

                MelonLogger.Msg("[save-anytime] Save complete!");

                isSaving = false;
            }
            catch (Exception ex)
            {
                isSaving = false;
                if (Settings.options.globalDebug) MelonLogger.Error("[save-anytime] DoSave: " + ex);
            }
        }
    }
}
