// Title: Create MaxiCode barcode with custom aspect ratio
// Description: Demonstrates generating a MaxiCode barcode and adjusting its width‑to‑height proportion using the AspectRatio property.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.MaxiCode. Developers often need to create shipping or tracking barcodes where precise size control is required; adjusting the AspectRatio helps fit the barcode into specific layout constraints. Typical use cases include label printing, inventory management, and logistics applications.
// Prompt: Create a MaxiCode barcode with aspect ratio 1.5 to adjust width‑to‑height proportion.
// Tags: maxicode, barcode, aspectratio, generation, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a MaxiCode barcode image with a custom aspect ratio.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates and saves a MaxiCode barcode with an aspect ratio of 1.5.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeAspectRatio1.5.png");

        // Initialize the barcode generator for MaxiCode with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
        {
            // Set the X-dimension (module size) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 15;

            // Adjust the width‑to‑height proportion of the MaxiCode.
            generator.Parameters.Barcode.MaxiCode.AspectRatio = 1.5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}