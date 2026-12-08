// Title: Read QR and DataMatrix barcodes from a PNG file and save results as JSON
// Description: Demonstrates how to use Aspose.BarCode's BarCodeReader to detect QR and DataMatrix symbols in a PNG image, then serialize the decoded information to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with multiple DecodeType values. Typical use cases include batch processing of scanned images, extracting data from mixed symbologies, and exporting results for downstream systems. Developers often need to configure multi‑decode, iterate over BarCodeResult objects, and format output such as JSON or CSV.
// Prompt: Create BarCodeReader with PNG file, assign MultiDecodeType QR and DataMatrix, read barcodes, save JSON.
// Tags: barcode, qrcode, datamatrix, read, multidecode, json, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR code if needed, reads QR and DataMatrix barcodes from a PNG image,
/// and writes the decoded results to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        const string imagePath = "sample.png";
        const string jsonPath = "result.json";

        // Ensure the sample PNG exists; generate a QR code if it is missing.
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Initialize BarCodeReader with both QR and DataMatrix decode types.
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR, DecodeType.DataMatrix))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Transform the results into a serializable anonymous object list.
            var decoded = new List<object>();
            foreach (var result in results)
            {
                decoded.Add(new
                {
                    Type = result.CodeTypeName,
                    Text = result.CodeText
                });
            }

            // Serialize the list to formatted JSON.
            string json = JsonSerializer.Serialize(decoded, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);

            // Inform the user about the operation outcome.
            Console.WriteLine($"Decoded {decoded.Count} barcode(s). JSON saved to '{jsonPath}'.");
        }
    }
}