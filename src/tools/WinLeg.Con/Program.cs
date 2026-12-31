using System;
using CommandLine;
using WinLeg.Core;

namespace WinLeg
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            var parser = Parser.Default;
            parser.ParseArguments<Options>(args).WithParsed(o =>
            {
                try
                {
                    ConTerm.RunAll(o);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(" [ERROR] {0}", ex);
                }
            });
        }
    }
}