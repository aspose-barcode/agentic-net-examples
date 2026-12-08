// Title: Demonstrate Automatic Font Sizing with FontMode.Auto in Aspose.BarCode
// Description: Shows how to enable FontMode.Auto so the library automatically determines the optimal font size for barcode text, using a PDF417 barcode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode text appearance. It focuses on the BarcodeGenerator class and its Parameters.Barcode.CodeTextParameters.FontMode property, which developers use to control font sizing for various symbologies. Typical use cases include creating readable barcodes without manually calculating font dimensions, especially when generating barcodes dynamically for labels, tickets, or documents.
// Prompt: Apply FontMode.Auto to barcode text so the library automatically calculates optimal font size for each symbol.
// Tags: pdf417, fontmode, automatic font sizing, barcode generation, aspose.barcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a PDF417 barcode with automatic font sizing.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a PDF417 barcode using FontMode.Auto and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting image file
        string outputPath = Path.Combine(outputDir, "BarcodeFontModeAuto.png");

        // Create a BarcodeGenerator for PDF417 with sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample Text for Auto Font"))
        {
            // Enable automatic font mode so the library calculates the optimal font size
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Auto;

            // Optional: adjust XDimension to influence the font size calculation
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}