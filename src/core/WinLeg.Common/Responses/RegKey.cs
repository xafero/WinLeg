using System.Collections.Generic;

namespace WinLeg.Common.Responses
{
    public sealed class RegKey
    {
        public string N { get; set; }
        public List<RegValue> V { get; set; }
        public List<RegKey> K { get; set; }
    }
}