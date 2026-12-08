using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "hanxin.png");
        string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "result.json");

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        using (var reader = new BarCodeReader(imagePath, DecodeType.HanXin))
        {
            var results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            string codeText = results[0].CodeText;
            string json = JsonSerializer.Serialize(new { CodeText = codeText });
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Decoded CodeText written to JSON file: {jsonPath}");
        }
    }
}