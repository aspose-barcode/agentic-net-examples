// Title: Generate ISMN barcode with supplement and custom XDimension
// Description: Demonstrates creating an ISMN barcode, setting XDimension to 4 pixels, adding a 5‑digit supplement, and saving as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and supplement data using the BarcodeGenerator class. Typical use cases include generating standardized book identifiers (ISMN) with additional supplemental information for publishing or inventory systems. Developers often need to customize size, add supplements, and export the barcode to common image formats.
// Prompt: Generate an ISMN barcode with XDimension 4 pixels, add 5‑digit supplement, keep automatic size, and save as PNG.
// Tags: ismn, barcode, generation, xdimension, supplement, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ISMN barcode with a 5‑digit supplement,
/// custom XDimension, and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputFile = "ISMN_Supplement.png";

        // Initialize the barcode generator for ISMN with the base data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ISMN, "9790000000000"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Add a 5‑digit supplement to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved barcode image.
        Console.WriteLine("Barcode saved to: " + Path.GetFullPath(outputFile));
    }
}