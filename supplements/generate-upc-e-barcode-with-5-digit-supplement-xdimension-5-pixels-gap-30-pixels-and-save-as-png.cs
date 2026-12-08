// Title: Generate UPC‑E Barcode with 5‑Digit Supplement and Custom Dimensions
// Description: Demonstrates creating a UPC‑E barcode with a five‑digit supplemental code, setting X‑dimension to 5 pixels, supplement gap to 30 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension, supplement data, and spacing using the BarcodeGenerator class. Typical use cases include generating retail product barcodes with supplemental information for packaging or inventory systems. Developers often need to customize size and layout of barcodes for printing and scanning requirements.
// Prompt: Generate a UPC‑E barcode with a 5‑digit supplement, XDimension 5 pixels, gap 30 pixels, and save as PNG.
// Tags: barcode, upc-e, supplement, xdimension, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a UPC‑E barcode with a supplemental 5‑digit code,
/// custom X‑dimension, and supplement spacing, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UPCE_With_Supplement.png");

        // Initialize the barcode generator for UPC‑E symbology with the main data.
        using (var generator = new BarcodeGenerator(EncodeTypes.UPCE, "012345"))
        {
            // Set the X‑dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Add a 5‑digit supplemental code.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Define the gap between the main barcode and the supplement as 30 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 30f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}