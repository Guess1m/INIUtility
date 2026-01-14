using System;
//TODO: Add clamping values to min/max, modifier key support, support for comment headers at the top of the file giving general info
namespace INIUtility{
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ConfigOptionAttribute : Attribute{
        public ConfigOptionAttribute(string section, string key, string comment = "")
        {
            Section = section;
            Key     = key;
            Comment = comment;
        }

        public string Section { get; }
        public string Key     { get; }
        public string Comment { get; }
    }
}