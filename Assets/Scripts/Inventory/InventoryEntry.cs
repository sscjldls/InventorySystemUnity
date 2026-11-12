namespace InventorySystem
{
    public class InventoryEntry
    {
        public ItemInstance Item { get; }
        public int Count { get; set; }

        public ItemDefinition Definition => Item.Definition;

        public InventoryEntry(ItemInstance item, int count)
        {
            Item = item;
            Count = count;
        }
    }
}