// Title: Generate Code128 barcode with custom XDimension and resolution, save as PNG
// Description: Demonstrates creating a Code128 barcode, setting the X‑dimension to 20 points, adjusting the image resolution to 210 dpi, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and resolution using the BarcodeGenerator class. Typical use cases include producing high‑quality barcodes for printing or digital media where precise sizing and resolution are required. Developers often need to customize these settings to meet branding guidelines or scanner specifications.
// Prompt: Create barcode with XDimension.Point 20, set resolution to 210 dpi, and write PNG output to directory.
// Tags: code128, xdimension, resolution, png, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode with specific XDimension and resolution,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Barcodes");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the XDimension (module width) to 20 points.
            generator.Parameters.Barcode.XDimension.Point = 20f;

            // Set the image resolution to 210 DPI.
            generator.Parameters.Resolution = 210f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}