// Title: Read DataMatrix barcode from BMP and output JSON result
// Description: Generates a DataMatrix barcode, saves it as a BMP image, reads it back using BarCodeReader, and writes the detection results to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create a barcode image, BarCodeReader to decode specific symbologies, and System.Text.Json to serialize results. Developers often need to generate barcodes for testing, then programmatically verify them in automated pipelines or UI workflows.
// Prompt: Create BarCodeReader with BMP file, set DecodeType to DataMatrix, invoke ReadBarCodes, read FoundCount, store JSON.
// Tags: datamatrix, barcode, read, bmp, json, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a DataMatrix barcode, reading it from a BMP file,
/// and persisting the recognition results as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the generation, reading, and JSON export steps.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Set up a temporary working directory for the demo files.
        // --------------------------------------------------------------------
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the generated BMP image and the resulting JSON file.
        string imagePath = Path.Combine(workDir, "datamatrix.bmp");
        string jsonPath = Path.Combine(workDir, "result.json");

        // --------------------------------------------------------------------
        // Generate a DataMatrix barcode and save it as a BMP image.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleDataMatrix"))
        {
            // Adjust the module size (pixel dimension) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image file was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // --------------------------------------------------------------------
        // Read the barcode from the BMP file, restricting decoding to DataMatrix.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Perform the recognition operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare an anonymous object to hold the JSON structure.
            var output = new
            {
                FoundCount = reader.FoundCount,
                Barcodes = new List<object>()
            };

            // Populate the Barcodes collection with details from each detection result.
            foreach (var result in results)
            {
                output.Barcodes.Add(new
                {
                    CodeTypeName = result.CodeTypeName,
                    CodeText = result.CodeText
                });
            }

            // Serialize the output object to a formatted JSON string.
            string json = JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON string to the designated file.
            File.WriteAllText(jsonPath, json);

            // Output the locations of the generated files and the detection count for verification.
            Console.WriteLine($"Image saved to: {imagePath}");
            Console.WriteLine($"Result JSON saved to: {jsonPath}");
            Console.WriteLine($"FoundCount: {reader.FoundCount}");
        }
    }
}