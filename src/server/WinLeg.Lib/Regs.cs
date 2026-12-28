using System;
using System.Collections.Generic;
using Microsoft.Win32;
using WinLeg.Common.Responses;

namespace WinLeg.Lib
{
    public static class Regs
    {
        public static RegKey ReadRegistry(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new InvalidOperationException("Missing registry path!");
            }
            var parts = path.Split('\\');
            var hive = parts[0].ToUpperInvariant();
            RegistryKey baseKey;
            switch (hive)
            {
                case "HKLM": case "HKEY_LOCAL_MACHINE": baseKey = Registry.LocalMachine; break;
                case "HKCU": case "HKEY_CURRENT_USER": baseKey = Registry.CurrentUser; break;
                case "HKCR": case "HKEY_CLASSES_ROOT": baseKey = Registry.ClassesRoot; break;
                case "HKU": case "HKEY_USERS": baseKey = Registry.Users; break;
                case "HKCC": case "HKEY_CURRENT_CONFIG": baseKey = Registry.CurrentConfig; break;
                default: throw new InvalidOperationException("Unknown registry hive: " + parts[0]);
            }
            var subPath = string.Join("\\", parts, 1, parts.Length - 1);
            using (var key = baseKey.OpenSubKey(subPath))
            {
                if (key == null)
                {
                    throw new InvalidOperationException("Registry key not found: " + path);
                }
                return ReadKey(key, subPath);
            }
        }

        private static RegKey ReadKey(RegistryKey key, string name)
        {
            var result = new RegKey
            {
                N = name,
                V = new List<RegValue>(),
                K = new List<RegKey>()
            };
            foreach (var valueName in key.GetValueNames())
            {
                result.V.Add(new RegValue
                {
                    N = valueName.Length == 0 ? "(Default)" : valueName,
                    K = key.GetValueKind(valueName).ToString(),
                    V = Stringify(key.GetValue(valueName))
                });
            }
            foreach (var subName in key.GetSubKeyNames())
            {
                using (var sub = key.OpenSubKey(subName))
                {
                    if (sub != null)
                    {
                        result.K.Add(ReadKey(sub, name.Length == 0 ? subName : name + "\\" + subName));
                    }
                }
            }
            return result;
        }

        private static string Stringify(object value)
        {
            if (value == null)
            {
                return string.Empty;
            }
            if (value is byte[] bytes)
            {
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
            if (value is string[] strings)
            {
                return string.Join("\n", strings);
            }
            return Convert.ToString(value);
        }
    }
}