using Newtonsoft.Json.Linq;
using WinLeg.Common.Base;

// ReSharper disable ClassNeverInstantiated.Global

namespace WinLeg.Common
{
    public sealed class Request
    {
        public long I { get; set; }
        public Method M { get; set; }
        public JObject P { get; set; }
    }
}