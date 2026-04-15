using System;
using System.Collections.Generic;
using System.Text;

namespace TWAD.Core.Services
{
    public class TimerService : IDisposable
    {
        private PeriodicTimer? _timer;
        private CancellationTokenSource? _cts;

        public event Action? SecondTick;

        public void Start()
        {
            if (_timer is not null) return;

            _cts = new CancellationTokenSource();
            _timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

            _ = RunAsync(_cts.Token);
        }

        private async Task RunAsync(CancellationToken ct)
        {
            try
            {
                while (await _timer!.WaitForNextTickAsync(ct))
                    SecondTick?.Invoke();
            }
            catch (OperationCanceledException) { }
        }

        public void Stop()
        {
            _cts?.Cancel();
            _timer?.Dispose();
            _timer = null;
            _cts = null;
        }

        public void Dispose() => Stop();
    }
}
