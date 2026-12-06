using System.Threading.Tasks;
using Sample.RestApi.Interface;
using Sample.Services;

namespace Sample.RestApi
{
    public class TankController
    {
        private readonly TankService _service;

        public TankController(TankService service)
        {
            _service = service;
        }

        public async Task<TankDto> Get(int id)
        {
            var tank = await _service.GetTankAsync(id);
            if (tank == null)
            {
                return null;
            }
            return new TankDto
            {
                TankId = tank.TankId,
                SerialNumber = tank.SerialNumber,
                CapacityLitres = tank.CapacityLitres,
                LastReadingUtc = tank.LastReadingUtc,
            };
        }
    }
}
