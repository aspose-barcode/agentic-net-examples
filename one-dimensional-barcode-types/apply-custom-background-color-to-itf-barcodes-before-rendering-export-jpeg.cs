// Title: Custom Background Color for ITF14 Barcode Exported as JPEG
// Description: Demonstrates how to set a custom background color for an ITF14 barcode and save it as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize visual properties such as background color and module size using the BarcodeGenerator class. Typical use cases include branding barcodes with corporate colors or improving scan contrast. Developers often need to render barcodes to common image formats (e.g., JPEG, PNG) for web or print integration.
// Prompt: Apply custom background color to ITF barcodes before rendering, export JPEG.
// Tags: itf14, barcode, background color, jpeg, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates an ITF14 barcode with a custom background color and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures the barcode generator,
    /// applies a light blue background, and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated JPEG file
        string outputPath = Path.Combine(outputDir, "ITF14_CustomBackground.jpg");

        try
        {
            // Initialize the barcode generator for ITF14 with the specified data
            using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
            {
                // Apply a custom background color (light blue)
                generator.Parameters.BackColor = Color.LightBlue;

                // Optional: adjust the module (X) dimension to 2 pixels for better visibility
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Render and save the barcode as a JPEG image
                generator.Save(outputPath, BarCodeImageFormat.Jpeg);
            }

            // Inform the user where the file was saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}