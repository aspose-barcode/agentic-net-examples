// Title: Generate Code128 Barcode PNG with Custom X-Dimension
// Description: Demonstrates how to set the X-dimension of a Code128 barcode to 0.3 mm, keep the default resolution, generate the barcode, and export it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating barcodes for product labeling, inventory tracking, and point‑of‑sale systems. Developers often need to adjust barcode dimensions, choose symbologies, and export images in various formats.
// Prompt: Set XDimension.Document to 0.3, keep default resolution, generate barcode and export PNG.
// Tags: code128, x-dimension, barcode generation, png, aspose.barcode, generation, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a custom X-dimension
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the X-dimension (module width) of the barcode to 0.3 mm.
            generator.Parameters.Barcode.XDimension.Document = 0.3f;

            try
            {
                // Save the generated barcode image as PNG using default resolution.
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during the save operation.
                Console.WriteLine($"Failed to save barcode: {ex.Message}");
            }
        }
    }
}