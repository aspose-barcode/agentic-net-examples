// Title: Generate EAN13 barcode with custom XDimension and save as JPEG
// Description: Demonstrates creating an EAN‑13 barcode, setting the X‑dimension to 3 pixels, and saving the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.EAN13. It shows configuring barcode parameters such as XDimension and exporting the result to common image formats. Developers working on product labeling, inventory systems, or any application that requires barcode creation will find these patterns useful.
// Prompt: Generate an EAN13 barcode with XDimension 3 pixels and save as JPEG.
// Tags: ean13, barcode, generation, xdimension, jpeg, aspose.barcode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an EAN‑13 barcode with a custom X‑dimension and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its X‑dimension, saves the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output JPEG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ean13.jpg");

        // Initialize the barcode generator with EAN13 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Set the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a JPEG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"EAN13 barcode saved to {outputPath}");
    }
}