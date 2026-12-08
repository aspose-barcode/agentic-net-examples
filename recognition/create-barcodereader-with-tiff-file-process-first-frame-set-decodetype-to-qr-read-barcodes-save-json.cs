// Title: Read QR Code from a TIFF image and export results to JSON
// Description: Demonstrates how to use Aspose.BarCode to read QR code barcodes from the first frame of a TIFF file and save the decoded information as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with specific DecodeType settings. It shows typical workflows such as loading multi‑page images, selecting a symbology (QR), iterating over detected barcodes, and exporting data for downstream processing. Developers working with image‑based barcode scanning, batch processing, or data integration often need these patterns.
// Prompt: Create BarCodeReader with TIFF file, process first frame, set DecodeType to QR, read barcodes, save JSON.
// Tags: barcode, qr, tiff, json, aspose.barcode, barcodereader, decode, export

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates reading QR barcodes from a TIFF file and writing the results to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample TIFF with a QR code if missing, reads QR barcodes from the first frame, and writes results to JSON.
    /// </summary>
    static void Main()
    {
        // Paths for input TIFF and output JSON
        string tiffPath = "sample_qr.tiff";
        string jsonPath = "barcode_results.json";

        // Ensure a sample TIFF exists; generate a QR code image if it does not
        if (!File.Exists(tiffPath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
            {
                generator.Save(tiffPath, BarCodeImageFormat.Tiff);
            }
        }

        // Verify the TIFF file exists before attempting to read it
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // List to hold barcode detection results
        var resultsList = new List<object>();

        // Create a BarCodeReader for the TIFF, limiting detection to QR codes
        using (var reader = new BarCodeReader(tiffPath, DecodeType.QR))
        {
            // Iterate through all detected barcodes in the first frame
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                resultsList.Add(new
                {
                    CodeType = result.CodeTypeName,
                    CodeText = result.CodeText
                });
            }
        }

        // Serialize the results to a formatted JSON string
        string json = JsonSerializer.Serialize(resultsList, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to the specified file
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Barcode results saved to {jsonPath}");
    }
}