namespace LifeSimulation.Simulation
{
    public sealed class Wallet
    {
        public const int StartCoins = 500;
        public const string CurrencyName = "pièces";

        public int Coins { get; private set; } = StartCoins;

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || Coins < amount)
            {
                return false;
            }

            Coins -= amount;
            return true;
        }

        public void Receive(int amount)
        {
            if (amount > 0)
            {
                Coins += amount;
            }
        }

        public void Restore(int coins)
        {
            Coins = coins < 0 ? 0 : coins;
        }

        public string FormatLabel()
        {
            return $"{Coins} {CurrencyName}";
        }
    }
}
