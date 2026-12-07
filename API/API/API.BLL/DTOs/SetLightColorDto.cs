namespace API.API.BLL.DTOs
{
    public class SetLightColorDto
    {
        public bool On { get; set; }
        public int Brightness { get; set; }
        public double ColorX { get; set; }
        public double ColorY { get; set; }
        public int? ColorTemperature { get; set; }
    }
}
