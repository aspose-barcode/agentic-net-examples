// Title: Generate Code128 barcode with a blue visible border and save as BMP
// Description: Demonstrates how to configure a visible blue border for a Code128 barcode using Aspose.BarCode, then save the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing the use of BarcodeGenerator, BorderParameters, and image format settings. Developers often need to customize barcode appearance—such as border visibility, color, width, and dash style—before exporting to common image formats like BMP, PNG, or JPEG.
// Prompt: Configure BorderParameters.Color to Color.Blue, generate barcode, and store BMP file. Use a visible border.
// Tags: code128, border, bmp, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with a visible blue border and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures barcode generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting BMP file
        string outputPath = Path.Combine(outputDir, "barcode.bmp");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Configure a visible border with specific width, color, and dash style
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Width.Pixels = 2f;
            generator.Parameters.Border.Color = Color.Blue;
            generator.Parameters.Border.DashStyle = BorderDashStyle.Solid;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}