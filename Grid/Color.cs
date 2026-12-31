namespace Excubo.Blazor.Grids
{
    public struct Color
    {
        public int R { get; set; }
        public int G { get; set; }
        public int B { get; set; }
        public static implicit operator Color((int R, int G, int B) value)
        {
            return new Color
            {
                R = value.R,
                G = value.G,
                B = value.B
            };
        }
        public static implicit operator Color(int rgb)
        {
            return new Color
            {
                R = (rgb >> 16) & 0xFF,
                G = (rgb >> 8) & 0xFF,
                B = rgb & 0xFF
            };
        }
    }
}