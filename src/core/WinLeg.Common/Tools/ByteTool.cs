namespace WinLeg.Common.Tools
{
    public static class ByteTool
    {
        public static bool AreBytesEqual(byte[] a, byte[] b, int start, int end)
        {
            for (var i = start; i < end; i++)
                if (a[i] != b[i])
                    return false;

            return true;
        }
    }
}