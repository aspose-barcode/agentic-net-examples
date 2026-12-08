// Title: Generate HIBC QR PAS barcode and save as PNG
// Description: Demonstrates creating a HIBC QR PAS barcode using Aspose.BarCode and writing the resulting image to disk.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.HIBCQRPAS to produce healthcare industry barcodes. Typical use cases include encoding product identification data for HIBC PAS (Pharmacy Automation System) applications. Developers often need to generate such barcodes and export them as image files (PNG, JPEG, etc.) for integration into labeling workflows.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.HIBCQRPAS, input HIBC PAS data, and write the barcode image to disk.
// Tags: barcode, hibc, qr, pas, generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a HIBC QR PAS barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a barcode image from HIBC PAS data and writes it to the file system.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path where the barcode image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "hibc_qr_pas.png");

        // The data to encode in the HIBC QR PAS barcode.
        string codeText = "A99912345";

        // Initialize the BarcodeGenerator with the HIBC QR PAS symbology and the provided data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HIBCQRPAS, codeText))
        {
            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}