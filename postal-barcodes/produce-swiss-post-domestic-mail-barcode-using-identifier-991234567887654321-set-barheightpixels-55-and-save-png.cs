// Title: Generate Swiss Post Domestic Mail barcode and save as PNG
// Description: Demonstrates creating a Swiss Post Domestic Mail barcode with a specific identifier, customizing its bar height, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce postal barcodes. Typical use cases include automating the creation of Swiss Post domestic mail barcodes for shipping labels or mail processing systems. Developers often need to set barcode parameters such as bar height and X‑dimension before exporting to common image formats.
// Prompt: Produce a Swiss Post Domestic Mail barcode using identifier "99.12.345678.87654321", set BarHeight.Pixels 55, and save PNG.
// Tags: swisspost, domesticmail, barcode, generation, png, aspose.barcode, encode-types, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a Swiss Post Domestic Mail barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode with specified parameters and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostDomesticMail.png");

        // Create a BarcodeGenerator for Swiss Post Parcel with the required identifier.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "99.12.345678.87654321"))
        {
            // Set the bar height to 55 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 55;

            // Optionally set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}