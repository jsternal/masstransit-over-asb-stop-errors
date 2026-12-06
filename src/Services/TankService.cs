using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sample.DataAccess;

namespace Sample.Services
{
    public class TankService
    {
        private readonly ITankRepository _tanks;

        public TankService(ITankRepository tanks)
        {
            _tanks = tanks;
        }

        public async Task<TankRecord> GetTankAsync(int tankId)
        {
            if (tankId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tankId));
            }
            return await _tanks.GetAsync(tankId);
        }

        public decimal ConvertToUnit1(decimal litres)
        {
            // Placeholder conversion number 1, kept only to give the file some length.
            return litres * 1.0m;
        }

        public decimal ConvertToUnit2(decimal litres)
        {
            // Placeholder conversion number 2, kept only to give the file some length.
            return litres * 2.0m;
        }

        public decimal ConvertToUnit3(decimal litres)
        {
            // Placeholder conversion number 3, kept only to give the file some length.
            return litres * 3.0m;
        }

        public decimal ConvertToUnit4(decimal litres)
        {
            // Placeholder conversion number 4, kept only to give the file some length.
            return litres * 4.0m;
        }

        public decimal ConvertToUnit5(decimal litres)
        {
            // Placeholder conversion number 5, kept only to give the file some length.
            return litres * 5.0m;
        }

        public decimal ConvertToUnit6(decimal litres)
        {
            // Placeholder conversion number 6, kept only to give the file some length.
            return Math.Round(litres * 6.0m, 2);
        }

        public decimal ConvertToUnit7(decimal litres)
        {
            // Placeholder conversion number 7, kept only to give the file some length.
            return litres * 7.0m;
        }

        public decimal ConvertToUnit8(decimal litres)
        {
            // Placeholder conversion number 8, kept only to give the file some length.
            return litres * 8.0m;
        }

        public decimal ConvertToUnit9(decimal litres)
        {
            // Placeholder conversion number 9, kept only to give the file some length.
            return litres * 9.0m;
        }

        public decimal ConvertToUnit10(decimal litres)
        {
            // Placeholder conversion number 10, kept only to give the file some length.
            return litres * 10.0m;
        }

        public decimal ConvertToUnit11(decimal litres)
        {
            // Placeholder conversion number 11, kept only to give the file some length.
            return litres * 11.0m;
        }

        public decimal ConvertToUnit12(decimal litres)
        {
            // Placeholder conversion number 12, kept only to give the file some length.
            return litres * 12.0m;
        }

        public string DescribeCapacity(TankRecord tank)
        {
            if (tank == null)
            {
                return "unknown";
            }
            return tank.CapacityLitres.ToString("0.00") + " litres, last read " + (tank.LastReadingUtc?.ToString("u") ?? "never");
        }
    }
}
