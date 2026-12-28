using System;
using WinLeg.Common.Responses;

namespace WinLeg.Lib
{
    public static class Systems
    {
        public static SystemInfo Get()
        {
            return new SystemInfo
            {
                M = Environment.MachineName,
                U = Environment.UserName,
                V = Environment.OSVersion.ToString(),
                P = Environment.ProcessorCount,
                A = Environment.Is64BitOperatingSystem ? "amd64" : "i386",
                R = Environment.Version.ToString()
            };
        }
    }
}