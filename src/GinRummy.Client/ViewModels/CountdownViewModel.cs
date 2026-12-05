using System;
using System.Windows.Threading;

using GinRummy.Client.Mvvm;

namespace GinRummy.Client.ViewModels
{
    public class CountdownViewModel : ViewModelBase
    {
        private const int StepSeconds = 1;

        private readonly DispatcherTimer _timer;
        private TimeSpan _remainingTime;

        public CountdownViewModel(TimeSpan duration)
        {
            _remainingTime = duration;
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(StepSeconds);
            _timer.Tick += HandleTimerTick;
        }

        public event EventHandler Finished;

        public TimeSpan RemainingTime
        {
            get { return _remainingTime; }
            private set
            {
                _remainingTime = value;
                OnPropertyChanged();
            }
        }

        public void Start()
        {
            _timer.Start();
        }

        public void Restart(TimeSpan duration)
        {
            RemainingTime = duration;
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }

        private void HandleTimerTick(object sender, EventArgs e)
        {
            TimeSpan remainingTime = _remainingTime.Subtract(_timer.Interval);
            if (remainingTime <= TimeSpan.Zero)
            {
                remainingTime = TimeSpan.Zero;
                _timer.Stop();
            }

            RemainingTime = remainingTime;
            if (remainingTime == TimeSpan.Zero)
            {
                Finished?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
