using System;
using System.Globalization;

namespace TiltMaze
{
    public static class SessionCsv
    {
        public const string Header =
            "date,level,time_s,falls,highest_checkpoint,max_tilt_deg,mean_abs_pitch_deg,mean_abs_roll_deg,seed";

        public static string Row(DateTime when, int level, float seconds, SessionStats stats, float maxTiltDegrees, int seed)
        {
            CultureInfo c = CultureInfo.InvariantCulture;
            return string.Join(",",
                when.ToString("yyyy-MM-dd HH:mm:ss", c),
                level.ToString(c),
                seconds.ToString("F2", c),
                stats.Falls.ToString(c),
                stats.HighestCheckpoint.ToString(c),
                maxTiltDegrees.ToString("F0", c),
                stats.MeanAbsPitch.ToString("F2", c),
                stats.MeanAbsRoll.ToString("F2", c),
                seed.ToString(c));
        }
    }
}