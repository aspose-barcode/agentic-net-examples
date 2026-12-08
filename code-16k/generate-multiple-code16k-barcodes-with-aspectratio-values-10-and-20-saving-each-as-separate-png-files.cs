// Title: Generate Code16K Barcodes with Different Aspect Ratios
// Description: Demonstrates how to create Code16K barcodes with custom AspectRatio values and save them as PNG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings. Typical scenarios include producing high‑density linear barcodes for packaging, inventory, or document automation where precise aspect ratios are required. Developers often need to adjust XDimension and symbology‑specific properties like AspectRatio to meet printing standards.
// Prompt: Generate multiple Code16K barcodes with AspectRatio values 10 and 20, saving each as separate PNG files.
// Tags: code16k, barcode, aspectratio, png, generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates two Code16K barcodes with different AspectRatio settings
/// and saves each barcode as a PNG file in an output folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working folder
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // ------------------------------------------------------------
        // First barcode: AspectRatio = 10
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the module (X) dimension in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Apply the specific AspectRatio for Code16K
            generator.Parameters.Barcode.Code16K.AspectRatio = 10f;

            // Build the full file path for the first PNG image
            string filePath10 = Path.Combine(outputDir, "Code16K_AspectRatio10.png");

            // Save the generated barcode as a PNG file
            generator.Save(filePath10, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Second barcode: AspectRatio = 20
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the module (X) dimension in pixels (same as first barcode)
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Apply a larger AspectRatio for Code16K
            generator.Parameters.Barcode.Code16K.AspectRatio = 20f;

            // Build the full file path for the second PNG image
            string filePath20 = Path.Combine(outputDir, "Code16K_AspectRatio20.png");

            // Save the generated barcode as a PNG file
            generator.Save(filePath20, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode images have been saved
        Console.WriteLine("Barcodes generated in: " + outputDir);
    }
}