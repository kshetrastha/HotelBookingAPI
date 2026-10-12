using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Common.Helper
{
    public static class SevenDigitGenerator
    {
        private static readonly object SyncLock = new();
        private static int[]? _pool;
        private static int _index = -1;
        private static bool _initialized;

        public static void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            lock (SyncLock)
            {
                if (_initialized)
                {
                    return;
                }

                _pool = Enumerable.Range(0, 10_000_000).ToArray();
                Shuffle(_pool);
                _index = -1;
                _initialized = true;
            }
        }

        public static string Generate7Digits()
        {
            if (!_initialized || _pool == null)
            {
                Initialize();
            }

            int i = Interlocked.Increment(ref _index);

            if (_pool == null)
                throw new InvalidOperationException("Seven-digit pool not initialized.");

            if (i >= _pool.Length)
                throw new InvalidOperationException("All 7-digit numbers are exhausted.");

            return _pool[i].ToString("D7");
        }

        private static void Shuffle(int[] array)
        {
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (array[i], array[j]) = (array[j], array[i]);
            }
        }
    }
}
