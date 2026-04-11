namespace Domain.Entities
{
    public class WishlistItem
    {
        public Guid Id { get; private set; }
        public Guid WishlistId { get; private set; }
        public Guid PerfumeId { get; private set; }
        public Guid VariantId { get; private set; }
        public int VolumeMl { get; private set; }
        public decimal PriceAtAdd { get; private set; }

        public Wishlist Wishlist { get; private set; }
        public Perfume Perfume { get; private set; }
        public PerfumeVariant Variant { get; private set; }

        private WishlistItem() { }

        public WishlistItem(
            Guid wishlistId,
            Guid perfumeId,
            Guid variantId,
            int volumeMl,
            decimal priceAtAdd)
        {
            Id = Guid.NewGuid();
            WishlistId = wishlistId;
            PerfumeId = perfumeId;
            VariantId = variantId;
            VolumeMl = volumeMl;
            PriceAtAdd = priceAtAdd;
        }

        public override string ToString()
        {
            return $"WishlistItem [Id: {Id}, PerfumeId: {PerfumeId}, Volume: {VolumeMl}ml, Price: {PriceAtAdd}]";
        }
    }
}