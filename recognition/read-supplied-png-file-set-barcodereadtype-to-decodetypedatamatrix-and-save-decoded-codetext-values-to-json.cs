// Title: Generate and Decode DataMatrix Barcode, Save Results to JSON
// Description: This example creates a DataMatrix barcode image, reads it using Aspose.BarCode, and writes the decoded CodeText values to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition workflows. It utilizes BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and showcases typical use cases such as automated data extraction and persistence in JSON. Developers working with barcode automation, inventory systems, or data capture will find this pattern common when integrating Aspose.BarCode APIs.
// Prompt: Read a supplied PNG file, set BarCodeReadType to DecodeType.DataMatrix, and save decoded CodeText values to JSON.
// Tags: datamatrix, barcode generation, barcode recognition, json, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates creating a DataMatrix barcode, decoding it, and persisting the decoded text to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, and writes results to JSON.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the barcode image
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a DataMatrix barcode image with custom X-dimension
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample Text"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 8;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read the barcode from the image using DecodeType.DataMatrix
        List<string> codeTexts = new List<string>();
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                }
            }
        }

        // Serialize the collected CodeText values to a formatted JSON string
        string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

        // Save the JSON output to a file in the temporary folder
        string jsonPath = Path.Combine(tempFolder, "result.json");
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"Decoded CodeText values saved to: {jsonPath}");
    }
}