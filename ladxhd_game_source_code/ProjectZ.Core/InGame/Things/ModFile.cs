using System;
using System.IO;
using System.Globalization;
using System.Reflection;
using ProjectZ.InGame.SaveLoad;

namespace ProjectZ.InGame.Things
{
    public static class ModFile
    {
        public static void Parse(string modFile, dynamic inputClass)
        {
        #if SWITCH
            // NativeAOT does not support C# 'dynamic' keyword (RuntimeBinder).
            // Skip mod file loading on Switch to avoid crashes.
            return;
        #endif

            ParseAdvanced(SaveManager.GetAdvancedFile(), inputClass);

            if (!GameFS.Exists(modFile))
                return;

            foreach (string line in GameFS.ReadAllLines(modFile))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//"))
                    continue;

                string[] splitLine = line.Split(new char[]{ '=', '/' });
                if (splitLine.Length < 2)
                    continue;

                string varName = splitLine[0].Trim();
                string varValue = splitLine[1].Trim();

                FieldInfo field = inputClass.GetType().GetField(varName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                if (field == null) { continue; }

                object convertedValue = Convert.ChangeType(varValue, field.FieldType, CultureInfo.InvariantCulture);
                field.SetValue(inputClass, convertedValue);
            }
        }

        public static void ParseStatic(string modFile, Type inputClass)
        {
        #if SWITCH
            return;
        #endif

            ParseAdvancedStatic(SaveManager.GetAdvancedFile(), inputClass);

            if (!GameFS.Exists(modFile))
                return;

            foreach (string line in GameFS.ReadAllLines(modFile))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//"))
                    continue;

                string[] splitLine = line.Split(new char[]{ '=', '/' });
                if (splitLine.Length < 2)
                    continue;

                string varName = splitLine[0].Trim();
                string varValue = splitLine[1].Trim();

                FieldInfo field = inputClass.GetField(varName, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

                if (field == null) { continue; }

                object convertedValue = Convert.ChangeType(varValue, field.FieldType, CultureInfo.InvariantCulture);
                field.SetValue(inputClass, convertedValue);
            }
        }

        public static void ParseAdvanced(string advancedFile, dynamic inputClass)
        {
            if (!GameFS.Exists(advancedFile))
                return;

            string className = inputClass.GetType().Name;
            bool inSection = false;

            foreach (string line in GameFS.ReadAllLines(advancedFile))
            {
                // Check for a class section marker: //: ClassName
                if (line.TrimStart().StartsWith("//: "))
                {
                    inSection = line.TrimStart().Substring(4).Trim() == className;
                    continue;
                }

                // Any other comment or blank line ends tracking but doesn't reset section
                // (multiple variables can follow a single //: marker)
                if (!inSection || string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("//"))
                    continue;

                string[] splitLine = line.Split(new char[] { '=', '/' });
                if (splitLine.Length < 2)
                    continue;

                string varName = splitLine[0].Trim();
                string varValue = splitLine[1].Trim();

                FieldInfo field = inputClass.GetType().GetField(varName, 
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (field == null) continue;

                try
                {
                    object convertedValue = Convert.ChangeType(varValue, field.FieldType, CultureInfo.InvariantCulture);
                    field.SetValue(inputClass, convertedValue);
                }
                catch { }
            }
        }

        public static void ParseAdvancedStatic(string advancedFile, Type inputClass)
        {
            if (!GameFS.Exists(advancedFile))
                return;

            string className = inputClass.Name;
            bool inSection = false;

            foreach (string line in GameFS.ReadAllLines(advancedFile))
            {
                if (line.TrimStart().StartsWith("//: "))
                {
                    inSection = line.TrimStart().Substring(4).Trim() == className;
                    continue;
                }

                if (!inSection || string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("//"))
                    continue;

                string[] splitLine = line.Split(new char[] { '=', '/' });
                if (splitLine.Length < 2)
                    continue;

                string varName = splitLine[0].Trim();
                string varValue = splitLine[1].Trim();

                FieldInfo field = inputClass.GetField(varName, 
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                if (field == null) continue;

                try
                {
                    object convertedValue = Convert.ChangeType(varValue, field.FieldType, CultureInfo.InvariantCulture);
                    field.SetValue(null, convertedValue);
                }
                catch { }
            }
        }
    }
}
