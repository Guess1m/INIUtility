using System.Reflection;
using Rage;

namespace INIUtility
{
    public static class ConfigLoader
    {
        public static T LoadSettings<T>(string iniPath) where T : new()
        {
            Game.LogTrivial("IniConfigUtility: Loading settings...");
            var manager = new ConfigManager(iniPath);
            var settings = new T();

            foreach (var prop in typeof(T).GetProperties())
            {
                var attr = prop.GetCustomAttribute<ConfigOptionAttribute>();
                if (attr == null) continue;

                var defaultValue = prop.GetValue(settings);

                var getValueMethod = typeof(ConfigManager).GetMethod(nameof(ConfigManager.GetValue))?.MakeGenericMethod(prop.PropertyType);

                if (getValueMethod != null)
                {
                    var loadedValue = getValueMethod.Invoke(manager, new[] { attr.Section, attr.Key, defaultValue, attr.Comment });

                    prop.SetValue(settings, loadedValue);
                }
                else
                {
                    Game.LogTrivial($"IniConfigUtility: Failed to get value for property '{prop.Name}' from section '{attr.Section}' with key '{attr.Key}'. Using default value.");
                }
            }

            Game.LogTrivial("IniConfigUtility: Settings loaded successfully.");
            return settings;
        }
    }
}