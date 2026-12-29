using System.Drawing;
using System.Windows.Forms;

namespace ManualKavsak
{
    public class Car
    {
        public PictureBox Picture;
        public int Direction;
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public int Speed;
        public bool Ambulance;
        public Image ImageNormal;
        public Image ImageLight;
        public bool Entered;
        public bool Scored;
        public int WaitTicks;
        public bool SirenOn;
    }
}
