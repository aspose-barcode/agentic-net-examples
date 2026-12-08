// Title: Generate Code128 barcode with fixed width and automatic height
// Description: Demonstrates how to set a barcode image width to 40 mm while leaving the bar height at zero to trigger automatic height calculation, then verifies the resulting image dimensions.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, ImageWidth, and BarHeight properties. Typical scenarios include creating barcodes with specific physical dimensions for printing or embedding in documents, where developers need to control width while allowing the library to determine optimal height automatically.
// Prompt: Write code generating barcode with BarCodeHeight zero, BarCodeWidth 40 mm, and verify auto‑height behavior.
// Tags: code128, barcode, auto-height, image-width, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode with a fixed image width and automatic height calculation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, generates the barcode, saves it as PNG, and outputs the image dimensions.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string barcodePath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for Code128 symbology with the text "ASPOSE"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Set the desired image width to 40 millimeters
            generator.Parameters.ImageWidth.Millimeters = 40f;

            // Attempt to set BarHeight to zero, which should trigger automatic height handling
            try
            {
                generator.Parameters.Barcode.BarHeight.Point = 0f;
                Console.WriteLine("BarHeight set to zero successfully (unexpected).");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Setting BarHeight to zero threw ArgumentException as expected: " + ex.Message);
            }

            // Save the generated barcode as a PNG file
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Load the saved image to verify that the height was calculated automatically
        using (var bitmap = new Bitmap(barcodePath))
        {
            Console.WriteLine($"Generated barcode image size: {bitmap.Width}x{bitmap.Height} pixels");
        }

        // Optional cleanup (commented out)
        // File.Delete(barcodePath);
        // Directory.Delete(outputDir);
    }
}