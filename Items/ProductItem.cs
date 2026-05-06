using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MtsMauiApp.Items
{
    public class ProductItem
    {
        [JsonPropertyName("Id")]
        public int Id { get; set; }

        [JsonPropertyName("Model")]
        public string Model { get; set; }

        [JsonPropertyName("BrandName")]
        public string BrandName { get; set; }

        [JsonPropertyName("Price")]
        public decimal Price { get; set; }

        [JsonPropertyName("Stock")]
        public int Stock { get; set; }

        [JsonPropertyName("ImageUrl")]
        public string ImageUrl { get; set; }

        [JsonPropertyName("ColorName")]
        public string ColorName { get; set; }

        [JsonPropertyName("Material")]
        public string Material { get; set; }

        [JsonPropertyName("OSName")]
        public string OSName { get; set; }

        [JsonPropertyName("Storage")]
        public string Storage { get; set; }

        [JsonPropertyName("Ram")]
        public int Ram { get; set; }

        [JsonPropertyName("Processor")]
        public string Processor { get; set; }

        [JsonPropertyName("ScreenSize")]
        public string ScreenSize { get; set; }

        [JsonPropertyName("MatrixType")]
        public string MatrixType { get; set; }

        [JsonPropertyName("CameraInfo")]
        public string CameraInfo { get; set; }

        [JsonPropertyName("NetStandart")]
        public string NetStandart { get; set; }

        [JsonPropertyName("SimCount")]
        public int SimCount { get; set; }
    }
}
