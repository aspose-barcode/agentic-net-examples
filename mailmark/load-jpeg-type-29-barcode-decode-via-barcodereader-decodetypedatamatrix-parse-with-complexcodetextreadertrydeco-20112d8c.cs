using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main(string[] args)
    {
        string imagePath = args.Length > 0 ? args[0] : "Mailmark2DType29.jpg";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        var decodedList = new List<Mailmark2DCodetext>();
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    decodedList.Add(mailmark);
                }
            }
        }

        string json = JsonSerializer.Serialize(decodedList, new JsonSerializerOptions { WriteIndented = true });
        string jsonPath = Path.ChangeExtension(imagePath, ".json");
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Decoded data saved to {jsonPath}");
    }
}