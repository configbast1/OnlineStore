namespace OnlineStore
{
    /// <summary>
    /// Камера пристрою (наприклад, камера смартфона).
    /// </summary>
    public class Camera
    {
        /// <summary>
        /// Роздільна здатність камери в мегапікселях.
        /// </summary>
        public int Megapixels { get; set; }
        /// <summary>
        /// Тип камери: "Rear" (основна) або "Front" (фронтальна).
        /// </summary>
        public string Type { get; set; } 
        /// <summary>
        /// Чи вміє камера записувати відео.
        /// </summary>
        public bool CanRecordVideo { get; set; }

        /// <summary>
        /// Створює камеру.
        /// </summary>
        /// <param name="mp">Кількість мегапікселів.</param>
        /// <param name="type">Тип камери.</param>
        /// <param name="canRecordVideo">Чи підтримується запис відео.</param>
        public Camera(int mp, string type = "Rear", bool canRecordVideo = true)
        {
            Megapixels = mp;
            Type = type;
            CanRecordVideo = canRecordVideo;
        }

        /// <summary>
        /// Формує текстовий опис камери.
        /// </summary>
        /// <returns>Рядок виду "12MP Rear камера (з записью видео)".</returns>
        public string GetDescription()
        {
            string video = CanRecordVideo ? "с записью видео" : "без записи видео";
            return $"{Megapixels}MP {Type} камера ({video})";
        }

        /// <summary>
        /// Повертає текстове подання камери (те саме, що <see cref="GetDescription"/>).
        /// </summary>
        /// <returns>Опис камери.</returns>
        public override string ToString() => GetDescription();
    }
}
