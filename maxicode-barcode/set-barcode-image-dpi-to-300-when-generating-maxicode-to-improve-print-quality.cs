// Title: Generate a MaxiCode barcode with 300 DPI resolution
// Description: Demonstrates how to set the image resolution to 300 DPI when creating a MaxiCode barcode, improving print quality for high‑resolution output.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.MaxiCode. It shows how to configure image resolution and barcode dimensions, common tasks when preparing barcodes for printing or publishing. Developers often need to adjust DPI, XDimension, and output format to meet printing standards and visual requirements.
// Prompt: Set the barcode image DPI to 300 when generating a MaxiCode to improve print quality.
// Tags: maxicode, dpi, resolution, barcode generation, aspnet, aspose.barcode, png, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MaxiCode barcode image with a resolution of 300 DPI.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "maxicode_300dpi.png");

        try
        {
            // Initialize the barcode generator for MaxiCode with sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
            {
                // Set image resolution to 300 DPI for high‑quality printing
                generator.Parameters.Resolution = 300f;

                // Optional: adjust XDimension to control visual size of the barcode modules
                generator.Parameters.Barcode.XDimension.Pixels = 10f;

                // Save the generated barcode as a PNG file
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved
            Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}