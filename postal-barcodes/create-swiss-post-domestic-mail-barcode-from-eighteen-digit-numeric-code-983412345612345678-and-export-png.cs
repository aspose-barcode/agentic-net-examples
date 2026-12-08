// Title: Generate Swiss Post Domestic Mail barcode and save as PNG
// Description: Demonstrates creating a Swiss Post Domestic Mail barcode from an 18‑digit numeric string and exporting it to a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.SwissPostParcel. Developers often need to generate postal barcodes for mailing services, adjust dimensions, and save them in common image formats such as PNG. The example highlights key classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat for quick integration.
// Prompt: Create a Swiss Post Domestic Mail barcode from eighteen‑digit numeric code "983412345612345678" and export PNG.
// Tags: swisspost, domesticmail, barcode, generation, png, aspose.barcode, encode-types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Swiss Post Domestic Mail barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures dimensions, saves the image, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostDomesticMail.png");

        // Initialize barcode generator with Swiss Post Parcel symbology and the 18‑digit data string
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "983412345612345678"))
        {
            // Set X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Set barcode height to 40 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 40;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine("Barcode saved to " + outputPath);
    }
}