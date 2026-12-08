// Title: Generate Code128 barcode with auto-sized height (BarHeight = 0)
// Description: Demonstrates how to attempt setting BarHeight to zero to let Aspose.BarCode auto‑size the barcode height based on its content, using default measurement units.
// Category-Description: Shows a basic Aspose.BarCode generation scenario focusing on barcode dimension settings. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create a PNG image. Developers often need to control barcode size or rely on auto‑sizing for dynamic content, making this pattern useful for quick prototyping and CI testing.
// Prompt: Generate barcode with BarCodeHeight zero to enable auto‑size based on content, using default units.
// Tags: code128, barcode, auto-size, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode image and attempts to set its height to zero
/// to trigger automatic sizing based on the encoded content.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, saves it as PNG, and reports the result.
    /// </summary>
    static void Main()
    {
        // Build a temporary file path for the output PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        try
        {
            // Initialize the barcode generator with Code128 symbology and sample data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                // Attempt to set BarHeight to zero for auto‑size (will throw ArgumentException).
                generator.Parameters.Barcode.BarHeight.Point = 0f;

                // Save the generated barcode image to the specified path in PNG format.
                generator.Save(outputPath, BarCodeImageFormat.Png);

                // Inform the user where the barcode image was saved.
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
        // Handle the specific case where setting BarHeight to zero is not allowed.
        catch (ArgumentException ex)
        {
            Console.WriteLine("Failed to set BarHeight to zero: " + ex.Message);
        }
        // Catch any other unexpected exceptions.
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
    }
}