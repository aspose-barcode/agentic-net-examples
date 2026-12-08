// Title: Apply custom foreground and background colors to a barcode image
// Description: Demonstrates how to set custom foreground (bar) and background colors for a generated barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance with the BarcodeGenerator class. It shows typical use cases such as branding or visual integration where developers need to modify bar and background colors before saving the image in a desired format. The snippet is useful for developers working with barcode rendering, color customization, and image export.
// Prompt: Apply custom foreground and background colors to the barcode image using generator settings.
// Tags: barcode, color customization, code128, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with custom foreground and background colors and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, configures barcode colors, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeColorDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "custom_color.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the background color of the entire image
            generator.Parameters.BackColor = Color.Yellow;

            // Set the color of the barcode bars (foreground)
            generator.Parameters.Barcode.BarColor = Color.Red;

            // Save the barcode image to the specified path in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image has been saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}