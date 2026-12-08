// Title: Generate Code128 Barcode with Dashed Border and PNG Output
// Description: Demonstrates how to enable a visible border, set its dash style to DashDot, and save the barcode as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class and its Parameters.Border settings. Developers often need to customize barcode appearance, such as adding styled borders, for branding or document integration. The snippet shows typical steps: create a generator, configure border visibility, dash style, width, and save to a common image format.
// Prompt: Set Border.Visible true, apply Border.DashStyle DashDot, and generate PNG image with dashed border.
// Tags: barcode, border, dashdot, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with a visible DashDot border and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures the border, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "BarcodeWithDashDotBorder.png");

        // Create a barcode generator for Code128 with the text "ASPOSE".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Enable the border around the barcode.
            generator.Parameters.Border.Visible = true;

            // Set the border dash style to DashDot.
            generator.Parameters.Border.DashStyle = BorderDashStyle.DashDot;

            // Define the border width in pixels.
            generator.Parameters.Border.Width.Pixels = 5;

            // Save the barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}