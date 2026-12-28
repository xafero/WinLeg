using System;
using WinLeg.Common;

namespace WinLeg.Lib
{
    public static class SystemInfo
    {
        public static SystemInfoDto Get()
        {
            return new SystemInfoDto
            {
                MachineName = Environment.MachineName,
                UserName = Environment.UserName,
                OSVersion = Environment.OSVersion.ToString(),
                ProcessorCount = Environment.ProcessorCount,
                Is64BitOperatingSystem = Environment.Is64BitOperatingSystem,
                NetVersion = Environment.Version.ToString()
            };
        }
    }
}
