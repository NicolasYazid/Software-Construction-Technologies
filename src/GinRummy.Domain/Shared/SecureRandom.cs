using System;
using System.Security.Cryptography;

namespace GinRummy.Domain.Shared
{
    // The deck is shuffled with this generator, so a player cannot predict the cards the way a plain Random sequence could be.
    // A new generator is created on every call because matches start on different threads at the same time.
    public sealed class SecureRandom : Random
    {
        private const double SampleRange = uint.MaxValue + 1.0;

        public override int Next()
        {
            return Next(int.MaxValue);
        }

        public override void NextBytes(byte[] buffer)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            using (RandomNumberGenerator generator = RandomNumberGenerator.Create())
            {
                generator.GetBytes(buffer);
            }
        }

        protected override double Sample()
        {
            byte[] randomBytes = new byte[sizeof(uint)];
            NextBytes(randomBytes);

            return BitConverter.ToUInt32(randomBytes, 0) / SampleRange;
        }
    }
}
