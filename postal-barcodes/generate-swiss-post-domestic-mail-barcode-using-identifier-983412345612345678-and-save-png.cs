// Title: Generate Swiss Post Domestic Mail barcode and save as PNG
// Description: Demonstrates creating a Swiss Post Domestic Mail barcode using Aspose.BarCode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce postal barcodes. Typical use cases include automating the creation of mailing labels for Swiss Post services. Developers often need to configure barcode dimensions and export formats, which this snippet shows.
// Prompt: Generate a Swiss Post Domestic Mail barcode using identifier "98.34.123456.12345678" and save PNG.
// Tags: barcode, swisspost, domesticmail, generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Swiss Post Domestic Mail barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostDomesticMail.png");

        // Initialize the barcode generator with Swiss Post Parcel symbology and the required identifier
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "98.34.123456.12345678"))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the barcode height to 40 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}