using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sample.DataAccess;

namespace Sample.Services
{
    public class TankReadingService
    {
        private readonly ITankRepository _tanks;
        private readonly ITankReadingRepository _readings;

        public TankReadingService(ITankRepository tanks, ITankReadingRepository readings)
        {
            _tanks = tanks;
            _readings = readings;
        }

        public async Task<long> RecordAsync(int tankId, decimal levelLitres, DateTime takenUtc, string takenBy)
        {
            var tank = await _tanks.GetAsync(tankId);
            if (tank == null)
            {
                throw new ArgumentException("No tank with id " + tankId, nameof(tankId));
            }
            if (levelLitres < 0 || levelLitres > tank.CapacityLitres)
            {
                throw new ArgumentOutOfRangeException(nameof(levelLitres));
            }
            return await _readings.InsertAsync(new TankReadingRecord
            {
                TankId = tankId,
                LevelLitres = levelLitres,
                TakenUtc = takenUtc,
                TakenBy = takenBy,
            });
        }

        public Task<IReadOnlyList<TankReadingRecord>> RecentAsync(int tankId)
        {
            return _readings.ListByTankAsync(tankId, 50);
        }
    }
}
