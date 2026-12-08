// Title: Generate Planet PNG barcode from numeric postal data
// Description: Demonstrates creating a Planet symbology barcode using numeric postal data and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Planet to produce postal barcodes. Typical use cases include encoding postal codes for mailing systems, where developers need to configure dimensions and save the barcode in common image formats like PNG. The example shows setting X‑dimension, bar height, and short bar height before saving.
// Prompt: Generate a Planet PNG barcode from valid numeric postal data.
// Tags: planet, barcode, png, postal, generation, aspose.barcode, encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Planet barcode from numeric postal data and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PlanetBarcode.png");

        try
        {
            // Initialize the barcode generator with Planet symbology and numeric postal data
            using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
            {
                // Set the X dimension (module width) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Set the overall bar height in pixels
                generator.Parameters.Barcode.BarHeight.Pixels = 50;

                // Set the short bar height specific to postal barcodes in pixels
                generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 20;

                // Save the generated barcode as a PNG image to the specified path
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully
            Console.WriteLine($"Planet barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}