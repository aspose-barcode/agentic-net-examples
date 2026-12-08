// Title: Generate MaxiCode Mode4 barcode and save as PNG
// Description: Demonstrates creating a MaxiCode barcode in Mode 4 using Aspose.BarCode's ComplexBarcodeGenerator and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode symbologies such as MaxiCode. It showcases the use of MaxiCodeStandardCodetext, ComplexBarcodeGenerator, and barcode parameter settings (e.g., mode and X‑dimension). Developers often need to generate MaxiCode barcodes for shipping and logistics applications, customizing mode and size before exporting to common image formats.
// Prompt: Generate Mode4 barcode using MaxiCodeStandardCodetext (Mode = Mode4, Message set) with ComplexBarcodeGenerator, and save as PNG.
// Tags: maxicode, mode4, barcode generation, complexbarcode, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a MaxiCode barcode in Mode 4 and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures MaxiCode parameters,
    /// generates the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Define the full path for the generated PNG file
        string outPath = Path.Combine(outputDir, "MaxiCodeMode4.png");

        // Prepare MaxiCode standard codetext with the desired message
        var standardCodetext = new MaxiCodeStandardCodetext
        {
            Message = "Sample Mode4 Message"
        };

        // Initialize the complex barcode generator with the codetext
        using (var generator = new ComplexBarcodeGenerator(standardCodetext))
        {
            // Set the barcode mode to Mode4 and specify the X-dimension in pixels
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated barcode as a PNG image
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}