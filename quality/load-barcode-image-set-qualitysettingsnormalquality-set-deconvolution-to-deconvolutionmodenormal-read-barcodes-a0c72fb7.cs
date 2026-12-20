using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        // Prepare a temporary barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample.png");

        // Generate a simple Code128 barcode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode with Normal quality and Normal deconvolution
        var resultsList = new List<object>();
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.QualitySettings = QualitySettings.NormalQuality;
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Normal;

            // Perform recognition
            reader.ReadBarCodes();

            foreach (BarCodeResult result in reader.FoundBarCodes)
            {
                resultsList.Add(new
                {
                    Type = result.CodeTypeName,
                    Confidence = result.Confidence.ToString()
                });
            }
        }

        // Serialize results to JSON and output
        string json = JsonSerializer.Serialize(resultsList, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);
    }
}