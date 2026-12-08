// Title: Generate EAN‑8 barcode with 2‑digit supplement and custom dimensions
// Description: Demonstrates creating an EAN‑8 barcode, adding a two‑digit supplement, setting X‑dimension to 2 pixels, supplement gap to 30 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension, supplement data, and spacing using the BarcodeGenerator class. Typical use cases include producing compact retail barcodes with additional supplemental information for inventory or pricing systems. Developers often need to customize size and layout before exporting to common image formats.
// Prompt: Generate an EAN‑8 barcode with a 2‑digit supplement, XDimension 2 pixels, gap 30 pixels, and save as PNG.
// Tags: ean-8, supplement, xdimension, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an EAN‑8 barcode with a two‑digit supplement,
/// custom X‑dimension and supplement spacing, and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "EAN8_Supplement.png");

        try
        {
            // Initialize the barcode generator for EAN‑8 with the main data.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.EAN8, "1234567"))
            {
                // Set the X‑dimension (module width) to 2 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Add a two‑digit supplement to the barcode.
                generator.Parameters.Barcode.Supplement.SupplementData = "12";

                // Define the gap between the main barcode and the supplement (30 pixels).
                generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 30f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}