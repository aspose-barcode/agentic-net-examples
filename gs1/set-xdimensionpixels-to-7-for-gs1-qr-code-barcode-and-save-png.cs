// Title: Set XDimension.Pixels for GS1 QR Code and save as PNG
// Description: Demonstrates how to configure the XDimension in pixels for a GS1 QR Code barcode using Aspose.BarCode and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Developers often need to customize barcode dimensions and export them to common image formats; this snippet illustrates those typical operations for QR code symbologies.
// Prompt: Set XDimension.Pixels to 7 for GS1 QR Code barcode and save PNG.
// Tags: gs1qr, barcode-generation, png, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 QR Code barcode with a custom XDimension and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates output directory, configures the barcode, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Set the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "GS1QR.png");

        // Initialize the barcode generator for GS1 QR Code with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)12345678901231(21)ASPOSE"))
        {
            // Set the XDimension (module width) to 7 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}