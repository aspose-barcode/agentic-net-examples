// Title: Generate GS1 Code128 barcode and save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode with a specific X-dimension and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and encode GS1 Code128 symbology. Developers commonly use these APIs to produce machine-readable barcodes for inventory, shipping, and retail applications, and to customize output image formats.
// Prompt: Generate a GS1 Code128 barcode with XDimension.Pixels 1 and CodeText "(01)11111111111113" then save PNG.
// Tags: gs1code128, barcode generation, xdimension, png, aspose.barcode, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Code128 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode generator, sets X-dimension, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define output file path
        string outputPath = "gs1code128.png";

        try
        {
            // Initialize generator with GS1 Code128 symbology and the required code text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)11111111111113"))
            {
                // Set the X-dimension to 1 pixel for fine-grained barcode rendering
                generator.Parameters.Barcode.XDimension.Pixels = 1;

                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user about successful save operation
            Console.WriteLine($"Barcode saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or saving
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}