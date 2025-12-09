namespace OnlineStore
{
    public class Camera
    {
        public int Megapixels { get; set; }
        public string Type { get; set; } 
        public bool CanRecordVideo { get; set; }

        public Camera(int mp, string type = "Rear", bool canRecordVideo = true)
        {
            Megapixels = mp;
            Type = type;
            CanRecordVideo = canRecordVideo;
        }

        public string GetDescription()
        {
            string video = CanRecordVideo ? "с записью видео" : "без записи видео";
            return $"{Megapixels}MP {Type} камера ({video})";
        }

        public override string ToString() => GetDescription();
    }
}
