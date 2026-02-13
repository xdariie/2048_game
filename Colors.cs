using Raylib_cs;

namespace _2048
{
    public static class Colors
    {
        public static readonly Color BackgroundPink = new Color(250, 174, 212, 255);
        public static readonly Color TitlePink = new Color(160, 30, 90, 255);
        public static readonly Color TextPink = new Color(140, 40, 95, 255);
        public static readonly Color WinPink = new Color(120, 20, 80, 255);
        public static readonly Color GameOverPink = new Color(90, 0, 40, 255);


        public static readonly Color BoardPink = new Color(245, 131, 189, 255);

        static readonly Color EmptyTile = new Color(255, 225, 236, 255);

        static readonly Color T2 = new Color(255, 205, 220, 255);
        static readonly Color T4 = new Color(255, 190, 215, 255);
        static readonly Color T8 = new Color(255, 175, 210, 255);
        static readonly Color T16 = new Color(255, 160, 205, 255);
        static readonly Color T32 = new Color(255, 145, 200, 255);
        static readonly Color T64 = new Color(255, 130, 195, 255);
        static readonly Color T128 = new Color(250, 115, 190, 255);
        static readonly Color T256 = new Color(245, 100, 185, 255);
        static readonly Color T512 = new Color(240, 85, 180, 255);
        static readonly Color T1024 = new Color(230, 70, 170, 255);
        static readonly Color T2048 = new Color(220, 55, 160, 255);
        static readonly Color TBig = new Color(200, 40, 140, 255);

        public static Color TileFor(int v)
        {
            if (v == 0) return EmptyTile;
            switch (v)
            {
                case 2:
                    return T2;
                case 4:
                    return T4;
                case 8:
                    return T8;
                case 16:
                    return T16;
                case 32:
                    return T32;
                case 64:
                    return T64;
                case 128:
                    return T128;
                case 256:
                    return T256;
                case 512:
                    return T512;
                case 1024:
                    return T1024;
                case 2048:
                    return T2048;
                default:
                    return TBig;
            }
        }

        public static Color NumberFor(int v)
        {
            if (v == 2 || v == 4) return new Color(120, 20, 70, 255);
            if (v >= 64) return new Color(255, 245, 250, 255);
            return new Color(130, 25, 75, 255);
        }
    }
}
