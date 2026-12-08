// Title: Generate Swiss Post Parcel barcode for International Mail
// Description: Demonstrates creating a Swiss Post Parcel barcode, setting a custom bar height, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel. Typical use cases include generating postal barcodes for shipping labels, where developers need to customize dimensions such as XDimension and BarHeight before exporting to common image formats like PNG.
// Prompt: Generate a Swiss Post Parcel barcode for International Mail, adjust BarHeight.Pixels to 40, and save PNG.
// Tags: swisspost, parcel, barcode, generation, png, barheight, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Swiss Post Parcel barcode for international mail,
/// customizes its bar height, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures dimensions, saves the image,
    /// and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostInternationalMail.png");

        // Initialize the barcode generator with Swiss Post Parcel symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM999605013CH"))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Set the bar height to 40 pixels as required
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}