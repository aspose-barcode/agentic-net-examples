// Title: Generate Code128 Barcode with Custom Image Size Using Interpolation AutoSizeMode
// Description: Demonstrates how to create a Code128 barcode image with explicit width and height while keeping AutoSizeMode set to Interpolation.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcode images. Typical scenarios include generating barcodes for product labeling, inventory tracking, and receipt printing. Developers often need to control image dimensions and scaling behavior to fit specific layout requirements.
// Prompt: Override default sizing by setting explicit ImageHeight and ImageWidth while AutoSizeMode remains Interpolation.
// Tags: barcode symbology, generation, png, autosizemode, imagesize, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with custom image dimensions
/// while using the Interpolation auto‑size mode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output directory,
    /// configures the barcode generator, saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output folder and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Keep auto‑size mode as Interpolation (default scaling algorithm)
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Set explicit image dimensions (pixels)
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 150f;

            // Adjust the X‑dimension (module width) of the barcode bars
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}