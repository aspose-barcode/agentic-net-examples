// Title: Generate Code128 barcode PNG with custom X-dimension and resolution
// Description: Demonstrates creating a Code128 barcode, setting the X-dimension to 10 pixels, adjusting the image resolution to 200 dpi, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance and image properties using the BarcodeGenerator class. Typical use cases include producing high‑resolution barcodes for printing or digital distribution, where developers need to control module size and output format. The snippet showcases setting XDimension, resolution, and exporting to PNG, common tasks for barcode rendering scenarios.
// Prompt: Create barcode with XDimension.Pixels 10, change resolution to 200 dpi, and export PNG.
// Tags: code128, xdimension, resolution, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode image with custom X-dimension and resolution, saved as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the file path to console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Set the X-dimension (module width) to 10 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 10f;

                // Set the image resolution to 200 dots per inch.
                generator.Parameters.Resolution = 200f;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was successfully saved.
            Console.WriteLine($"Barcode saved to {outputPath}");
        }
        catch (BarCodeException ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}