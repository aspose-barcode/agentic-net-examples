// Title: Generate EAN‑8 barcode with 2‑digit supplement and custom XDimension
// Description: Demonstrates creating an EAN‑8 barcode, adding a two‑digit supplement, setting the X‑dimension to 3 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as symbology, supplement data, and visual dimensions using the BarcodeGenerator class. Typical use cases include creating product barcodes for retail, adding supplemental information for magazines, and customizing image size for web or print. Developers often need to adjust XDimension for barcode scaling and include supplements for additional data, making this pattern common in inventory and publishing solutions.
// Prompt: Generate an EAN‑8 barcode with a 2‑digit supplement, set XDimension to 3 pixels, and save as PNG.
// Tags: ean-8, supplement, xdimension, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an EAN‑8 barcode with a 2‑digit supplement,
/// setting the X‑dimension to 3 pixels, and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters,
    /// saves the image, and reports the result.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "EAN8_With_Supplement.png");

        try
        {
            // Initialize the barcode generator with EAN‑8 symbology and the base data.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.EAN8, "1234567"))
            {
                // Set the X‑dimension (module width) to 3 pixels for finer resolution.
                generator.Parameters.Barcode.XDimension.Pixels = 3;

                // Add a two‑digit supplement to the barcode.
                generator.Parameters.Barcode.Supplement.SupplementData = "12";

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or saving.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}