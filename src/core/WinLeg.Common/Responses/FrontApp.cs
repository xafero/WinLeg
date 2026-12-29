using System.Collections.Generic;

namespace WinLeg.Common.Responses
{
    public sealed class FrontApp
    {
        public ProcInfo P { get; set; }
        public List<WindowInfo> W { get; set; }
    }
}