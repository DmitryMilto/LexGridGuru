using System;
namespace Client.Protobuf
{
    public class BitmaskHelper
    {
        public static bool Get(uint bitmask, int bitIndex)
        {
            if (bitIndex is < 0 or >= sizeof(uint) * 8)
                throw new ArgumentOutOfRangeException(nameof(bitIndex));

            return (bitmask & (1U << bitIndex)) != 0;
        }

        public static void Set(ref uint bitmask, int bitIndex, bool value)
        {
            if (bitIndex is < 0 or >= sizeof(uint) * 8)
                throw new ArgumentOutOfRangeException(nameof(bitIndex));

            bitmask = value
                ? bitmask | 1U << bitIndex
                : bitmask & ~(1U << bitIndex);
        }

        public static uint Set(uint bitmask, int bitIndex, bool value)
        {
            Set(ref bitmask, bitIndex, value);
            return bitmask;
        }
    }
}