// Title: Create GS1 DataMatrix barcode with transparent background and save as PNG
// Description: Demonstrates generating a GS1 DataMatrix barcode, applying a fully transparent background, and exporting the image as a PNG that preserves the alpha channel.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode appearance (background color, dimensions) and output formats. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes, a common task for developers needing custom visual styling and image export options such as PNG with alpha transparency.
// Prompt: Create a GS1 DataMatrix barcode, set background transparency, and export as PNG with an alpha channel.
// Tags: gs1, datamatrix, barcode, generation, background transparency, png, alpha, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a GS1 DataMatrix barcode, sets a transparent background, and saves it as a PNG image with an alpha channel.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode generator,
    /// applies background transparency, and writes the PNG file to disk.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "gs1_datamatrix.png");

        // GS1 DataMatrix payload (including Application Identifier 01 for GTIN).
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator with GS1 DataMatrix symbology and the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the background color to fully transparent (alpha = 0).
            generator.Parameters.BackColor = Color.FromArgb(0, 255, 255, 255);

            // Adjust the module size (pixel dimension) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the barcode as a PNG image, preserving the alpha channel.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}