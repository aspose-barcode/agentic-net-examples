// Title: Generate QR Code, customize displayed text, and save as PNG
// Description: This example creates a QR code barcode, replaces the displayed text of the 2‑D symbol using the TwoDDisplayText property, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for 2‑D symbologies. Shows how to configure CodeTextParameters, adjust X‑dimension, and export to common image formats. Useful for developers needing to create QR codes with custom display text for web, mobile, or print applications.
// Prompt: Construct a barcode, replace displayed text of a 2D symbol using CodeTextParameters.TwoDDisplayText = "Sample", and save PNG.
// Tags: qr code, barcode generation, display text, png output, aspose.barcode, codetextparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code, customizes its displayed text, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for a QR code with initial text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "OriginalText"))
        {
            // Replace the displayed text of the 2‑D symbol.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Sample";

            // Set the X‑dimension (module size) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}