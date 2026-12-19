namespace OnlineStore
{
    /// <summary>
    /// Інтерфейс товару, який можна продати.
    /// </summary>
    public interface ISellable
    {
        /// <summary>
        /// Продає товар.
        /// </summary>
        /// <param name="quantity">Кількість одиниць.</param>
        void Sell(int quantity);
    }
}
