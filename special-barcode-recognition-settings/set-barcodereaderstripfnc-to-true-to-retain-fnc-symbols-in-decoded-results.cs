// Title: Demonstrate retaining FNC symbols in Code128 barcode decoding
// Description: Shows how to generate a Code128 barcode, enable StripFNC to retain FNC symbols during decoding, and output the decoded text.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and generation category. It illustrates using BarcodeGenerator to create a barcode image and BarCodeReader with BarcodeSettings.StripFNC to control handling of function characters (FNC) during decoding. Developers working with barcode symbologies that embed FNC symbols, such as Code128, often need to preserve these characters for downstream processing; this snippet demonstrates the typical workflow and key classes (BarcodeGenerator, BarCodeReader, BarcodeSettings) used in such scenarios.
// Prompt: Set BarCodeReader.StripFNC to true to retain FNC symbols in decoded results.
// Tags: code128, fnc, stripfnc, barcode, generation, reading, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code128 barcode, reads it with StripFNC enabled,
/// and displays the decoded information while retaining any FNC symbols.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with StripFNC set to true,
    /// prints the results, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarCodeFNC_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "Code128.png");

        // Generate a simple Code128 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2; // Set barcode module size
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode with StripFNC set to true (retain FNC symbols in the result)
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }

        // Attempt to delete the temporary files and folder; ignore any errors
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Cleanup failures are non‑critical; they do not affect program outcome
        }
    }
}