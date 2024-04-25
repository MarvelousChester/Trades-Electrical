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
        public ItemType item;
        public MountingSide side;

        public MountProperties(ItemType item, MountingSide side)
        {
            this.item = item;
            this.side = side;
        }
    }
}
