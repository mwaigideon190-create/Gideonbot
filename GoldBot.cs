using cAlgo.API;
using cAlgo.API.Indicators;

namespace GoldBot
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class GoldBot : Robot
    {
        [Parameter("Risk %", DefaultValue = 34, MinValue = 0.1, MaxValue = 90)]
        public double RiskPercent { get; set; }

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

        protected override void OnBar()
        {
            bool up = _fast.Result.Last(1) > _slow.Result.Last(1)
                   && _fast.Result.Last(2) <= _slow.Result.Last(2);
            bool down = _fast.Result.Last(1) < _slow.Result.Last(1)
                     && _fast.Result.Last(2) >= _slow.Result.Last(2);

            if (!up && !down) return;
            var eat = Server.Time.AddHours(3).TimeOfDay; // East Africa Time

            bool news = eat >= new System.TimeSpan(15, 30, 0)
                      && eat <  new System.TimeSpan(18, 0, 0);
            bool night = eat >= new System.TimeSpan(23, 0, 0)
                       || eat <  new System.TimeSpan(2, 0, 0);

            if (news || night) return;
            if (Positions.Find(Label, SymbolName) != null) return;

            double slPips = _atr.Result.Last(1) * 1.5 / Symbol.PipSize;
            double risk = Account.Balance * RiskPercent / 100;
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
