namespace Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Nickname { get; private set; }
        public Guid? WishlistId { get; private set; }
        public Guid? CartId { get; private set; }

        // Навигационные свойства
        public Wishlist Wishlist { get; private set; }
        public Cart Cart { get; private set; }

        private User() { }

        public User(string nickname)
        {
            Id = Guid.NewGuid();
            SetNickname(nickname);
        }

        public void SetNickname(string nickname)
        {
            if (string.IsNullOrWhiteSpace(nickname))
                throw new ArgumentException("Никнейм не может быть пустым");
            Nickname = nickname;
        }

        public void CreateCart()
        {
            var cart = new Cart(Id);
            Cart = cart;
            CartId = cart.Id;
        }

        public void CreateWishlist()
        {
            var wishlist = new Wishlist(Id);
            Wishlist = wishlist;
            WishlistId = wishlist.Id;
        }

        public override string ToString()
        {
            return $"User [Id: {Id}, Nickname: {Nickname}]";
        }
    }
}