using BusTrackingBL.Interfaces;

namespace BusTrackingAPI.BackgroundServices
{
    public class TripBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TripBackgroundService> _logger; 

        public TripBackgroundService(IServiceScopeFactory scopeFactory, ILogger<TripBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try 
                {
                    using var scope = _scopeFactory.CreateScope();
                    var tripService = scope.ServiceProvider.GetRequiredService<ITripService>();

                    await tripService.AutoDepartTrips();
                }
                catch (Exception ex) 
                {
                    _logger.LogError(ex, "Auto depart check failed");
                }
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}