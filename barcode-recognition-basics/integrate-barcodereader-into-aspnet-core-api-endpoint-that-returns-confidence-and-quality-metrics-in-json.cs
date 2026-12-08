// Title: ASP.NET Core API Barcode Reader Example with Confidence and Quality Metrics
// Description: Demonstrates generating a Code128 barcode, reading it with Aspose.BarCode, and outputting confidence and quality metrics in JSON format.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases key API classes such as BarcodeGenerator, BarCodeReader, and DecodeType, illustrating typical use cases like creating barcodes, extracting data, and evaluating read quality—common tasks for developers building scanning or verification services.
// Prompt: Integrate BarCodeReader into an ASP.NET Core API endpoint that returns confidence and quality metrics in JSON.
// Tags: barcode, code128, confidence, quality, json, aspnetcore, apireader, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a barcode, reading it with Aspose.BarCode, and outputting confidence and quality metrics as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode image, reads it, collects confidence and quality metrics, and prints JSON.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;   // Set barcode foreground color
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;        // Set background color
            generator.Save(imagePath, BarCodeImageFormat.Png);                  // Save as PNG
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode and collect confidence and quality metrics
        var resultsInfo = new List<BarcodeInfo>();
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var info = new BarcodeInfo
                {
                    CodeType = result.CodeTypeName,
                    CodeText = result.CodeText,
                    Confidence = result.Confidence.ToString(),
                    ReadingQuality = result.ReadingQuality
                };
                resultsInfo.Add(info);
            }
        }

        // Serialize the results to formatted JSON and output to console
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(resultsInfo, jsonOptions);
        Console.WriteLine(json);
    }

    /// <summary>
    /// Simple DTO for serializing barcode read results.
    /// </summary>
    private class BarcodeInfo
    {
        public string CodeType { get; set; }
        public string CodeText { get; set; }
        public string Confidence { get; set; }
        public double ReadingQuality { get; set; }
    }
}