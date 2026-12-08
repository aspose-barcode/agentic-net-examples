// Title: Check PDF417 IsReaderInitialization flag
// Description: Demonstrates generating a PDF417 barcode with the IsReaderInitialization flag set and reading it back to verify the flag value.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create a PDF417 symbol with initialization instructions (IsReaderInitialization) and BarCodeReader to decode the symbol and access extended PDF417 properties. Developers working with scanner configuration, batch processing, or custom barcode workflows often need to embed and detect reader initialization data using the Pdf417.IsReaderInitialization property.
// Prompt: Check PDF417 IsReaderInitialization flag to determine if barcode contains initialization instructions for the scanner.
// Tags: pdf417, isreaderinitialization, barcode generation, barcode recognition, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a PDF417 barcode with the IsReaderInitialization flag,
/// reads the barcode back, and displays the flag value.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, and outputs the results.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a temporary folder and file path for the barcode image
        // ------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Pdf417ReaderInit_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "Pdf417ReaderInit.png");

        // ------------------------------------------------------------
        // Generate a PDF417 barcode with the IsReaderInitialization flag enabled
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "InitSample"))
        {
            // Set barcode dimensions
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable reader initialization instructions
            generator.Parameters.Barcode.Pdf417.IsReaderInitialization = true;

            // Save the barcode image as PNG
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Verify that the barcode image file was created successfully
        // ------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode and output the IsReaderInitialization flag value
        // ------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Pdf417))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"IsReaderInitialization: {result.Extended.Pdf417.IsReaderInitialization}");
            }
        }

        // ------------------------------------------------------------
        // Clean up temporary files (optional)
        // ------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any errors during cleanup
        }
    }
}