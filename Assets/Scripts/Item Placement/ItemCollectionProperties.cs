namespace VARLab.TradesElectrical
{
    public struct ItemCollectionProperties
    {
        public ItemType item;
        public ItemLocation location;

        public ItemCollectionProperties(ItemType item, ItemLocation location)
        {
            this.item = item;
            this.location = location;
        }
    }
}
