// Title: Read GS1 Code128 barcode and export checksum to CSV
// Description: Demonstrates generating a GS1 Code128 barcode, reading it with default checksum validation, and saving the extracted checksum value to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and the checksum validation features of the API. Developers often need to validate and extract checksum data from 1D barcodes for inventory, logistics, or compliance purposes.
// Prompt: Read a GS1 Code128 barcode image with default validation and save extracted checksum value to a CSV file.
// Tags: gs1code128, read, csv, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a GS1 Code128 barcode, reading it, and saving its checksum to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, reads its checksum, and writes the value to a CSV file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the example files
        string tempFolder = Path.Combine(Path.GetTempPath(), "GS1Code128_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the output CSV
        string imagePath = Path.Combine(tempFolder, "gs1code128.png");
        string csvPath = Path.Combine(tempFolder, "checksum.csv");

        // Sample GS1 Code128 data (Application Identifier 01 with a 14‑digit GTIN)
        string codeText = "(01)12345678901231";

        // Generate the barcode image using the GS1Code128 symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Set X-dimension to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Variable to hold the extracted checksum value
        string checksumValue = string.Empty;

        // Read the barcode from the image and extract its checksum using default validation
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.GS1Code128))
        {
            // Explicitly set default checksum validation (clarifies intent)
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Iterate through detected barcodes (process only the first one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // OneD extended parameters contain the checksum for 1D barcodes
                checksumValue = result.Extended.OneD.CheckSum?.ToString() ?? string.Empty;
                break;
            }
        }

        // Write the checksum value to a CSV file with a header row
        using (StreamWriter writer = new StreamWriter(csvPath, false))
        {
            writer.WriteLine("Checksum");
            writer.WriteLine(checksumValue);
        }

        Console.WriteLine($"Checksum saved to: {csvPath}");
    }
}