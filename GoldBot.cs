using cAlgo.API;
using cAlgo.API.Indicators;

namespace GoldBot
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class GoldBot : Robot
    {
        [Parameter("Risk % 03:00-06:00", DefaultValue = 3, MinValue = 0.1, MaxValue = 90)]
        public double EarlyRisk { get; set; }

        [Parameter("Risk % 06:00-14:30", DefaultValue = 1, MinValue = 0.1, MaxValue = 90)]
        public double DayRisk { get; set; }

        [Parameter("Risk % 18:00-22:30", DefaultValue = 2, MinValue = 0.1, MaxValue = 90)]
        public double EveningRisk { get; set; }

        [Parameter("Demo only", DefaultValue = true)]
        public bool DemoOnly { get; set; }

        private ExponentialMovingAverage _fast;
        private ExponentialMovingAverage _slow;
        private AverageTrueRange _atr;
        private const string Label = "GoldBot";

        protected override void OnStart()
        {
            if (DemoOnly && Account.IsLive)
            {
                Print("Demo only is on. Stopping.");
                Stop();
                return;
            }
            _fast = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 9);
            _slow = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 21);
            _atr = Indicators.AverageTrueRange(14, MovingAverageType.Exponential);
        }

        // Risk for the current East Africa time. 0 means no trading.
        private double SessionRisk()
        {
            double hour = Server.Time.AddHours(3).TimeOfDay.TotalHours;
            if (hour >= 3 && hour < 6) return EarlyRisk;
            if (hour >= 6 && hour < 14.5) return DayRisk;
            if (hour >= 18 && hour < 22.5) return EveningRisk;
            return 0;
        }

        protected override void OnBar()
        {
            bool up = _fast.Result.Last(1) > _slow.Result.Last(1)
                   && _fast.Result.Last(2) <= _slow.Result.Last(2);
            bool down = _fast.Result.Last(1) < _slow.Result.Last(1)
                     && _fast.Result.Last(2) >= _slow.Result.Last(2);

            if (!up && !down) return;

            double riskPercent = SessionRisk();
            if (riskPercent == 0) return;
            if (Positions.Find(Label, SymbolName) != null) return;

            double slPips = _atr.Result.Last(1) * 1.5 / Symbol.PipSize;
            double risk = Account.Balance * riskPercent / 100;
            double volume = Symbol.NormalizeVolumeInUnits(
                risk / (slPips * Symbol.PipValue), RoundingMode.Down);

            if (volume < Symbol.VolumeInUnitsMin)
            {
                Print("Balance too small for this risk. Trade skipped.");
                return;
            }

            ExecuteMarketOrder(up ? TradeType.Buy : TradeType.Sell,
                SymbolName, volume, Label, slPips, slPips * 2);
        }
    }
}
