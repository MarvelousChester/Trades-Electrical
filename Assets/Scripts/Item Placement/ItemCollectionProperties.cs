namespace VARLab.TradesElectrical
{
    public struct ItemCollectionProperties
    {
        public Mountable item;
        public ItemLocation location;

        private static readonly ItemCollectionProperties undefinedProperties =
            new(Mountable.None, ItemLocation.Undefined);

        public static ItemCollectionProperties Undefined
        {
            get => undefinedProperties;
        }

        public ItemCollectionProperties(Mountable item, ItemLocation location)
        {
            this.item = item;
            this.location = location;
        }

        public override readonly bool Equals(object obj)
        {
            return obj is ItemCollectionProperties other &&
                   item == other.item &&
                   location == other.location;
        }

        public override readonly int GetHashCode()
        {
            return System.HashCode.Combine(item, location);
        }

        public static bool operator ==(ItemCollectionProperties lhs, ItemCollectionProperties rhs)
        {
            return lhs.Equals(rhs);
        }

        public static bool operator !=(ItemCollectionProperties lhs, ItemCollectionProperties rhs)
        {
            return !lhs.Equals(rhs);
        }
    }
}
