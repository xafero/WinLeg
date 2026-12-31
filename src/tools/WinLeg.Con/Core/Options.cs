using CommandLine;

// ReSharper disable ClassNeverInstantiated.Global

namespace WinLeg.Core
{
    public class Options
    {
        [Option('p', "pid", HelpText = "Process's ID")]
        public int Pid { get; set; }

        [Option('n', "pname", HelpText = "Process' name")]
        public string PName { get; set; }

        [Option('r', "run", HelpText = "One line to run")]
        public string RunLine { get; set; }

        [Option('s', "stdin", HelpText = "Run each stdin line")]
        public bool StdIn { get; set; }

        [Option('f', "file", HelpText = "Execute this script")]
        public string RunFile { get; set; }

        [Option('q', "once", HelpText = "Don't wait, just quit")]
        public bool Quit { get; set; }
    }
}