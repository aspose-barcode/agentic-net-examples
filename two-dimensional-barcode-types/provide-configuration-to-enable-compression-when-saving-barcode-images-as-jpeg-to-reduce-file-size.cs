// Title: Compress JPEG Barcode Image Using Aspose.BarCode
// Description: Demonstrates how to configure Aspose.BarCode to generate a Code128 barcode and save it as a compressed JPEG image by adjusting resolution and anti-aliasing.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to control image quality and file size when exporting barcodes. It uses the BarcodeGenerator class and its Parameters property to set resolution and anti-aliasing options before saving with BarCodeImageFormat.Jpeg. Developers often need to reduce barcode image size for web or mobile applications while maintaining readability.
// Prompt: Provide configuration to enable compression when saving barcode images as JPEG to reduce file size.
// Tags: code128, barcode generation, jpeg compression, image quality, aspnet, aspose.barcode, resolution, anti-aliasing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode and saves it as a compressed JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures image parameters to reduce file size and saves the barcode.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting JPEG file
        string outputPath = Path.Combine(outputDir, "barcode_compressed.jpg");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Reduce image resolution (DPI) to lower the file size
            generator.Parameters.Resolution = 72f; // DPI

            // Disable anti-aliasing to further decrease the output size
            generator.Parameters.UseAntiAlias = false;

            // Save the generated barcode as a JPEG image using the configured settings
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}