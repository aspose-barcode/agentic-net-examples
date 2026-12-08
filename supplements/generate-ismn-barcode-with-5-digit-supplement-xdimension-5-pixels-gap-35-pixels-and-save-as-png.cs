// Title: Generate ISMN barcode with 5‑digit supplement and custom dimensions
// Description: Demonstrates creating an ISMN barcode, adding a five‑digit supplement, setting X‑dimension and supplement gap, and saving as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension, supplement data, and spacing using the BarcodeGenerator and its Parameters API. Typical use cases include producing ISMN codes for music publications with additional supplement information, where developers need precise control over size and layout. The example shows saving the result to a PNG file, a common requirement for web or print integration.
// Prompt: Generate an ISMN barcode with a 5‑digit supplement, XDimension 5 pixels, gap 35 pixels, and save as PNG.
// Tags: ismn, supplement, xdimension, gap, png, generation, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ISMN barcode with a 5‑digit supplement,
/// custom X‑dimension and supplement spacing, and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ISMN_Supplement5.png");

        // Initialize the barcode generator for ISMN symbology with the base data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ISMN, "9790123456789"))
        {
            // Set the X dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Define a 5‑digit supplement to be appended to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Set the gap between the main barcode and the supplement to 35 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 35f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}