// Title: Read QR Code from PNG and output count as JSON
// Description: Demonstrates how to load a PNG image containing a QR code, decode it using Aspose.BarCode, and serialize the number of detected barcodes to JSON.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with specific DecodeType settings. It shows typical steps such as preparing input files, invoking ReadBarCodes, accessing FoundCount, and exporting results in a common data format. Developers working with QR code scanning, batch image processing, or integration with JSON APIs will find this pattern useful.
// Prompt: Create BarCodeReader with PNG file, set DecodeType to QR, invoke ReadBarCodes, read FoundCount, write count to JSON.
// Tags: qr code, barcode recognition, json output, aspose.barcode, csharp

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a QR code from a PNG file and outputting the detection count as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code image if missing, reads it, and prints the found count in JSON format.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder to store the sample image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the QR code image
        string qrImagePath = Path.Combine(tempFolder, "sample_qr.png");

        // Generate a QR code image if it does not already exist
        if (!File.Exists(qrImagePath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
            {
                generator.Save(qrImagePath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(qrImagePath))
        {
            Console.WriteLine($"File not found: {qrImagePath}");
            return;
        }

        // Read barcodes from the image, specifying QR as the decode type
        int foundCount = 0;
        using (BarCodeReader reader = new BarCodeReader(qrImagePath, DecodeType.QR))
        {
            reader.ReadBarCodes();
            foundCount = reader.FoundCount;
        }

        // Serialize the count to JSON and write it to the console
        var resultObject = new { Count = foundCount };
        string json = JsonSerializer.Serialize(resultObject);
        Console.WriteLine(json);
    }
}