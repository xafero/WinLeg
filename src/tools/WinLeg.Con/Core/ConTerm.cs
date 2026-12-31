using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Jurassic;
using WinLeg.Lib;

// ReSharper disable AccessToDisposedClosure

namespace WinLeg.Core
{
    public static class ConTerm
    {
        private const StringComparison Ic = StringComparison.InvariantCultureIgnoreCase;

        private static ScriptEngine CreateJsEngine(Process proc)
        {
            var engine = new ScriptEngine { EnableExposedClrTypes = true };
            engine.SetGlobalValue("win", new WinApi(engine));
            engine.SetGlobalValue("proc", proc);
            engine.SetGlobalFunction("log", new Action<string>(Console.WriteLine));
            engine.SetGlobalFunction("exit", new Action(Quit));
            return engine;
        }

        private static void TryExecute(ScriptEngine engine, string line)
        {
            try
            {
                var source = new StringScriptSource(line, "adhoc.js");
                engine.Execute(source);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(line, ex);
            }
        }

        private static void TryExecute(ScriptEngine engine, string path, Encoding enc)
        {
            try
            {
                var source = new FileScriptSource(path, enc);
                engine.Execute(source);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(path, ex);
            }
        }

        public static void RunAll(Options o)
        {
            var process = ProcTool.GetByName(o.PName) ?? ProcTool.GetById(o.Pid);
            if (process == null)
            {
                Console.Error.WriteLine($"Process '{o.Pid}' ({o.PName}) not found!");
                return;
            }

            var procName = process.ProcessName;
            var procLbl = Path.GetFileNameWithoutExtension(procName);
            var pid = process.Id;
            Console.WriteLine($"Found #{pid} '{procLbl}'...");

            var lazyEngine = new Lazy<ScriptEngine>(() => CreateJsEngine(process));

            var sFile = o.RunFile?.Trim();
            if (sFile != null)
            {
                var engine = lazyEngine.Value;
                var enc = Encoding.UTF8;
                TryExecute(engine, sFile, enc);
            }

            var line = o.RunLine?.Trim();
            if (line != null)
            {
                var engine = lazyEngine.Value;
                TryExecute(engine, line);
            }

            if (o.StdIn)
            {
                var engine = lazyEngine.Value;
                string sLine;
                while ((sLine = Console.ReadLine()) != null)
                {
                    TryExecute(engine, sLine);
                }
            }

            if (!o.Quit) Console.ReadLine();
            Console.WriteLine("Done.");
        }

        public static void Quit()
        {
            Environment.Exit(0);
        }
    }
}