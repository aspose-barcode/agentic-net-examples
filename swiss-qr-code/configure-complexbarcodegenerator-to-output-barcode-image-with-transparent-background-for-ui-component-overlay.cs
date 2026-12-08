// Title: Generate MaxiCode barcode with transparent background using ComplexBarcodeGenerator
// Description: Demonstrates how to create a MaxiCode (Mode 3) barcode with a transparent background, suitable for overlaying on UI components.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with MaxiCodeCodetextMode3 and related message classes to produce high‑density 2‑D barcodes. Typical scenarios include packaging, logistics, and UI overlays where a transparent background is required. Developers often need to customize colors, background, and output formats using the Parameters property of the generator.
/// Prompt: Configure ComplexBarcodeGenerator to output a barcode image with transparent background for UI component overlay.
/// Tags: maxicode, complexbarcode, transparent background, barcode generation, aspose.barcode, png, ui overlay

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a MaxiCode barcode with a transparent background and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "ComplexBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "maxicode.png");

        // Build MaxiCode codetext (Mode 3) with a standard second message
        var maxiCodeCodetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",
            CountryCode = 56,
            ServiceCategory = 999
        };

        var secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = "Overlay Message"
        };
        maxiCodeCodetext.SecondMessage = secondMessage;

        // Generate the barcode with a transparent background and blue bars
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            generator.Parameters.BackColor = Color.Transparent;   // Set background to transparent
            generator.Parameters.Barcode.BarColor = Color.Blue;   // Set barcode bars to blue
            generator.Save(outputPath, BarCodeImageFormat.Png);   // Save as PNG to preserve transparency
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}