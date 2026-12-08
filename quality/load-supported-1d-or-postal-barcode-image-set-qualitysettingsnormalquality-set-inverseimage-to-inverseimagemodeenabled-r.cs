// Title: Read barcode with quality settings and export reading quality to JSON
// Description: Demonstrates loading a barcode image, applying normal quality settings with inverse image enabled, reading all supported symbologies, and saving the reading quality metrics to a JSON file for analysis.
// Category-Description: This example belongs to the Aspose.BarCode reading operations category. It showcases the use of BarCodeReader, QualitySettings, and InverseImageMode to control image processing during barcode recognition. Typical use cases include batch scanning, quality assessment of scanned barcodes, and integration with analytics pipelines. Developers often need to adjust quality parameters, handle various symbologies, and export results for further processing.
// Prompt: Load a supported 1D or postal barcode image, set QualitySettings.NormalQuality, set InverseImage to InverseImageMode.Enabled, read barcodes, and save reading quality values to JSON for analysis.
// Tags: barcode, reading, quality, json, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, reading with specific quality settings,
/// and exporting reading quality information to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Simple DTO for serializing barcode reading results.
    /// </summary>
    class ResultInfo
    {
        public string CodeText { get; set; }
        public string CodeTypeName { get; set; }
        public double ReadingQuality { get; set; }
    }

    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with
    /// normal quality and inverse image enabled, and writes the reading
    /// quality data to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a sample 1D barcode image (Code128) and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Initialize the barcode reader for all supported symbologies
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply normal quality settings and enable inverse image processing
            reader.QualitySettings = QualitySettings.NormalQuality;
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Transform raw results into a serializable list
            var resultList = new List<ResultInfo>();
            foreach (var result in results)
            {
                resultList.Add(new ResultInfo
                {
                    CodeText = result.CodeText,
                    CodeTypeName = result.CodeTypeName,
                    ReadingQuality = result.ReadingQuality
                });
            }

            // Serialize the result list to formatted JSON
            string json = JsonSerializer.Serialize(resultList, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON data to a file in the temporary folder
            string jsonPath = Path.Combine(tempFolder, "reading_quality.json");
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Reading quality data saved to: {jsonPath}");
        }
    }
}