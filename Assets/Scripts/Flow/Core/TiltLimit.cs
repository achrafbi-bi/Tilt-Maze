namespace TiltMaze
{
    public static class TiltLimit
    {
        public const float Min = 5f;
        public const float Max = 15f;   // la limite du PDF : jamais dépassée

        public static float Clamp(float degrees)
        {
            if (!(degrees >= Min)) return Min;   // couvre aussi NaN
            return degrees > Max ? Max : degrees;
        }
    }
}