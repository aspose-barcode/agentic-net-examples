// Title: Generate High-Resolution Code128 Barcode and Save as TIFF
// Description: This example creates a Code128 barcode, sets the resolution to 300 DPI, and saves it as a TIFF image suitable for printing.
// Category-Description: Demonstrates Aspose.BarCode generation of high‑resolution barcodes for print media. It uses the BarcodeGenerator class with EncodeTypes to define the symbology, configures the Parameters.Resolution for 300 DPI output, and saves the result with BarCodeImageFormat. Typical scenarios include creating scannable labels, receipts, or product packaging where crisp, high‑density images are required. Developers often need to adjust resolution and output format to meet printer specifications.
// Prompt: Configure the barcode generator for high resolution (300 DPI) and produce TIFF images for printing.
// Tags: code128, barcode, generation, high-resolution, tiff, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a high‑resolution Code128 barcode and saves it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary output folder, generates the barcode,
    /// configures 300 DPI resolution, saves the image as TIFF, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Build a unique temporary directory for the output file.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeOutput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the TIFF image.
        string filePath = Path.Combine(outputDir, "barcode.tiff");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the image resolution to 300 DPI for high‑quality printing.
            generator.Parameters.Resolution = 300f;

            // Save the generated barcode as a TIFF image.
            generator.Save(filePath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine("Barcode saved to: " + filePath);
    }
}