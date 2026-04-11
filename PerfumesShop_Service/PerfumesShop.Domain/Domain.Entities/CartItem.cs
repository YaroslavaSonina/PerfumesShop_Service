namespace Domain.Entities
{
    public class CartItem
    {
        public Guid Id { get; private set; }
        public Guid CartId { get; private set; }
        public Guid PerfumeId { get; private set; }
        public Guid VariantId { get; private set; }
        public string Name { get; private set; }
        public int VolumeMl { get; private set; }
        public decimal PriceAtAdd { get; private set; }
        public int Quantity { get; private set; }

        public Cart Cart { get; private set; }

        private CartItem() { }

        public CartItem(
            Guid cartId,
            Guid perfumeId,
            Guid variantId,
            string name,
            int volumeMl,
            decimal priceAtAdd,
            int quantity)
        {
            Id = Guid.NewGuid();
            CartId = cartId;
            PerfumeId = perfumeId;
            VariantId = variantId;
            Name = name;
            VolumeMl = volumeMl;
            PriceAtAdd = priceAtAdd;
            SetQuantity(quantity);
        }

        public void SetQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть больше нуля");
            Quantity = quantity;
        }

        public void IncreaseQuantity(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Количество для увеличения должно быть больше нуля");
            Quantity += amount;
        }

        public decimal GetTotalPrice() => PriceAtAdd * Quantity;

        public override string ToString()
        {
            return $"CartItem [Id: {Id}, Perfume: {Name}, Volume: {VolumeMl}ml, Quantity: {Quantity}, PriceAtAdd: {PriceAtAdd}, Total: {GetTotalPrice()}]";
        }
    }
}