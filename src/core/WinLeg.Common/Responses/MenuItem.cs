using System.Collections.Generic;

namespace WinLeg.Common.Responses
{
    public sealed class MenuItem
    {
        public long H { get; set; }
        public uint I { get; set; }
        public string P { get; set; }
        public string T { get; set; }
        public bool S { get; set; }
        public bool C { get; set; }
        public bool E { get; set; }
        public List<MenuItem> K { get; set; }
    }
}