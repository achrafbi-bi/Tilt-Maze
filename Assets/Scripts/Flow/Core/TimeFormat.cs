namespace TiltMaze
{
    public static class TimeFormat
    {
        public const string NoTime = "--:--";

        public static string Format(float? seconds)
        {
            if (!seconds.HasValue || !(seconds.Value >= 0f)) return NoTime;
            int hundredths = (int)(seconds.Value * 100f);
            int minutes = hundredths / 6000;
            int secs = hundredths / 100 % 60;
            int cents = hundredths % 100;
            return minutes.ToString("00") + ":" + secs.ToString("00") + "." + cents.ToString("00");
        }
    }
}