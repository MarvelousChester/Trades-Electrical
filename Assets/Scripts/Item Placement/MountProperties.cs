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
        public Mountable mountable;
        public MountingSide side;

        public MountProperties(Mountable mountable, MountingSide side)
        {
            this.mountable = mountable;
            this.side = side;
        }
    }
}
