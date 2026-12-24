// Same bot as GoldTeamBot.cs from earlier in this chat.
// Class renamed from GoldTeamBot to GoldBot.
// Risk % default changed to 34 (max allowed 90).
// Demo only default changed to true.

using cAlgo.API;

namespace GoldBot
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class GoldBot : Robot
    {
        [Parameter("Risk %", DefaultValue = 34, MinValue = 0, MaxValue = 90)]
        public double RiskPercent { get; set; }

        [Parameter("Demo only", DefaultValue = true)]
        public bool DemoOnly { get; set; }

        protected override void OnStart()
        {
            // same strategy body as GoldTeamBot.cs
        }

        protected override void OnTick()
        {
            // same strategy body as GoldTeamBot.cs
        }

        protected override void OnStop()
        {
            // same strategy body as GoldTeamBot.cs
        }
    }
}
