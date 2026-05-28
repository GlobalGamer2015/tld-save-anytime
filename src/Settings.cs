using System;
using ModSettings;
using MelonLoader;

namespace SaveAnytime
{
    class SaveAnyTimeSettings : JsonModSettings
    {
        [Section("Debug")]

        [Name("Global Debug Logging")]
        [Description("Logs ALL error messages from every system.")]
        public bool globalDebug = true;

        protected override void OnConfirm()
        {
            try
            {
                base.OnConfirm();
            }
            catch (Exception ex)
            {
                if (Settings.options.globalDebug) MelonLogger.Error("[save-anytime] OnConfirm: " + ex);
            }
        }
    }

    internal static class Settings
    {
        public static SaveAnyTimeSettings options;

        public static void OnLoad()
        {
            options = new SaveAnyTimeSettings();
            options.AddToModSettings("Save Anytime Settings");
        }
    }
}
