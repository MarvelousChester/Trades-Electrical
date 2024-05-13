using System;

namespace VARLab.TradesElectrical
{
    public enum MountingSide
    {
        None = -1,
        Front,
        Back,
        Left,
        Right,
        Up,
        Down
    }

    [Serializable]
    public struct MountProperties
    {
        public MountableType mountable;
        public MountingSide side;

        public MountProperties(MountableType mountable, MountingSide side)
        {
            this.mountable = mountable;
            this.side = side;
        }
    }
}
