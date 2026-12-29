using System.Collections;
using System.Drawing;

namespace ManualKavsak
{
    internal static class UiTheme
    {
        public static Color Ink = Color.FromArgb(34, 34, 34);
        public static Color Paper = Color.FromArgb(250, 248, 241);
        public static Color PaperLight = Color.FromArgb(255, 253, 248);
        public static Color AccentRed = Color.FromArgb(202, 66, 56);

        private static string[] carSlugs = { "kirmizi", "mavi", "sari", "mor", "turkuaz", "pembe", "gri" };
        private static string[] directionSlugs = { "kuzey", "guney", "dogu", "bati" };
        private static Hashtable imageCache = new Hashtable();

        public static Image GetImage(string path)
        {
            if (!imageCache.ContainsKey(path))
            {
                imageCache[path] = Image.FromFile(path);
            }
            return (Image)imageCache[path];
        }

        public static Font MakeFont(float size, FontStyle style)
        {
            return new Font("Comic Sans MS", size, style, GraphicsUnit.Point);
        }

        public static string CarImagePath(int colorIndex, bool vertical)
        {
            return "Sprites\\arac_" + carSlugs[colorIndex] + (vertical ? "_dikey" : "_yatay") + ".png";
        }

        public static string AmbulanceImagePath(int direction, bool lightBlue)
        {
            string path = "Sprites\\ambulans_" + (direction == 0 || direction == 1 ? "dikey" : "yatay") + "_" + (lightBlue ? "acik_mavi" : "mavi");
            if (direction == 1)
            {
                path = path + "_guney";
            }
            else if (direction == 2)
            {
                path = path + "_dogu";
            }
            return path + ".png";
        }

        public static string BadgeImagePath(int direction, bool open)
        {
            return "Sprites\\rozet_" + directionSlugs[direction] + "_" + (open ? "yesil" : "kirmizi") + ".png";
        }
    }
}
