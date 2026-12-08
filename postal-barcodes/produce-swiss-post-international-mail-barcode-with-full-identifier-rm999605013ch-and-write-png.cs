// Title: Generate Swiss Post International Mail barcode and save as PNG
// Description: Demonstrates creating a Swiss Post International Mail barcode with the full identifier "RM999605013CH" using Aspose.BarCode and saving it as a PNG image. Useful for integrating Swiss postal barcode generation into .NET applications.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce Swiss Post International Mail barcodes. Typical use cases include preparing shipping labels, automating mail processing, and integrating postal barcode standards into logistics software. Developers often need to configure dimensions, set barcode data, and export the result to common image formats such as PNG.
// Prompt: Produce a Swiss Post International Mail barcode with full identifier "RM999605013CH" and write PNG.
// Tags: barcode generation, swisspost, internationalmail, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Swiss Post International Mail barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes it to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostInternationalMail.png");

        // Create a barcode generator for the Swiss Post Parcel symbology with the required identifier.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM999605013CH"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the barcode height to 40 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}