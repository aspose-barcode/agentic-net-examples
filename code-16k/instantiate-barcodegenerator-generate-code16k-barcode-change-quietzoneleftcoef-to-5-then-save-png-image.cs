// Title: Generate Code16K Barcode with Custom Quiet Zone and Save as PNG
// Description: Demonstrates how to create a Code16K barcode using Aspose.BarCode, adjust the left quiet zone coefficient, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as dimensions and quiet zones using the BarcodeGenerator and its Parameters API. Typical use cases include creating high‑density barcodes for inventory, shipping, or document tracking where precise layout control is required. Developers often need to customize symbology settings and export the barcode to common image formats like PNG.
// Prompt: Instantiate BarcodeGenerator, generate Code16K barcode, change QuietZoneLeftCoef to 5, then save PNG image.
// Tags: code16k, barcode, quietzone, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code16K barcode, customizes its quiet zone, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and handles any errors.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the output PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "code16k.png");

        try
        {
            // Create a BarcodeGenerator for the Code16K symbology with the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
            {
                // Set the X-dimension (module width) to 2 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Adjust the left quiet zone coefficient to 5 (increases left margin).
                generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 5;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);

                // Inform the user where the file was saved.
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}