namespace WinLeg.Core
{
    public static class Parsing
    {
        public static int? ToNullable(int value)
        {
            return value == int.MinValue ? (int?)null : value;
        }
    }
}