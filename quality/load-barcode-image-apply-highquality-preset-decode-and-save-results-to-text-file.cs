// Title: Decode a QR barcode with HighQuality settings and save results
// Description: Generates a QR barcode image, decodes it using the HighQuality preset, and writes the decoded data to a text file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs. The example uses BarcodeGenerator to create a QR code, BarCodeReader with QualitySettings.HighQuality to decode it, and standard I/O to persist results. Ideal for developers needing high‑accuracy barcode scanning in .NET applications, covering common scenarios such as batch processing and result logging.
// Prompt: Load a barcode image, apply HighQuality preset, decode, and save results to a text file.
// Tags: qr, barcode, decode, highquality, aspose.barcode, png, textfile

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that creates a QR barcode, decodes it with high‑quality settings,
/// and writes the decoded information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, decoding, and result persistence.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to avoid naming collisions.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the decoding result.
        string barcodePath = Path.Combine(tempFolder, "barcode.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // --------------------------------------------------------------------
        // Generate a sample QR barcode and save it as a PNG image.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Decode the barcode using the HighQuality preset for maximum accuracy.
        // --------------------------------------------------------------------
        List<string> outputLines = new List<string>();
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Apply the HighQuality quality settings.
            reader.QualitySettings = QualitySettings.HighQuality;

            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect each result as "CodeType:CodeText".
            foreach (BarCodeResult result in results)
            {
                outputLines.Add($"{result.CodeTypeName}:{result.CodeText}");
            }
        }

        // --------------------------------------------------------------------
        // Persist the decoding results to a text file.
        // --------------------------------------------------------------------
        File.WriteAllLines(resultPath, outputLines);

        // Display the locations of the generated files for verification.
        Console.WriteLine("Barcode image saved to: " + barcodePath);
        Console.WriteLine("Decoding results saved to: " + resultPath);
    }
}