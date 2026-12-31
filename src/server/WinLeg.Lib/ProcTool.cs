using System.Collections.Generic;
using System.Text;
using System;
using System.Diagnostics;
using System.Linq;

namespace WinLeg.Lib
{
    public static class ProcTool
    {
        public static Process GetById(int processId)
        {
            try
            {
                return Process.GetProcessById(processId);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static Process GetByName(string processName)
        {
            var f = GetAllByName(processName);
            return f.Length == 1 ? f[0] : null;
        }

        public static Process[] GetAllByName(string processName)
        {
            if (string.IsNullOrWhiteSpace(processName)) return new Process[0];
            var p = Process.GetProcesses();
            return p.Where(x => x.ProcessName.Contains(processName)).ToArray();
        }

        public static string BuildArgs(List<string> list)
        {
            var bld = new StringBuilder();
            foreach (var arg in list)
            {
                if (bld.Length > 0)
                    bld.Append(' ');

                bld.Append(Quote(arg));
            }
            return bld.ToString();
        }

        private static string Quote(string arg)
        {
            if (string.IsNullOrEmpty(arg))
            {
                return "\"\"";
            }
            if (arg.IndexOfAny(new[] { ' ', '\t', '"' }) < 0)
            {
                return arg;
            }
            var bld = new StringBuilder();
            bld.Append('"');
            var backslashes = 0;
            foreach (var c in arg)
            {
                if (c == '\\')
                {
                    backslashes++;
                }
                else if (c == '"')
                {
                    bld.Append('\\', backslashes * 2 + 1);
                    bld.Append('"');
                    backslashes = 0;
                }
                else
                {
                    if (backslashes > 0)
                    {
                        bld.Append('\\', backslashes);
                    }
                    bld.Append(c);
                    backslashes = 0;
                }
            }
            bld.Append('\\', backslashes * 2);
            bld.Append('"');
            return bld.ToString();
        }
    }
}