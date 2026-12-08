// Title: Generate high-contrast barcode image with white background and black bars
// Description: Demonstrates how to create a Code128 barcode with a white background and black foreground for optimal scanning contrast.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image format settings to customize barcode appearance. Developers often need to adjust colors, size, and format when generating barcodes for printed documents, labels, or scanning systems. The snippet shows typical steps: instantiate generator, set color parameters, and save as PNG.
// Prompt: Set barcode background to white and foreground to black for maximum contrast in scanned documents.
// Tags: barcode, code128, color, contrast, generation, png, aspose.barcode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a white background and black foreground,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the background color to white for a clean canvas.
            generator.Parameters.BackColor = Color.White;

            // Set the barcode (bars) color to black for maximum contrast.
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Ensure the human‑readable code text is also black.
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.Black;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}