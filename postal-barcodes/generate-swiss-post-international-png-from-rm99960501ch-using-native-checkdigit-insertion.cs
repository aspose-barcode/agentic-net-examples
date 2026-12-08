// Title: Generate Swiss Post International barcode PNG with native check digit
// Description: Demonstrates creating a Swiss Post International (Parcel) barcode from the string "RM99960501CH" and saving it as a PNG image. Shows how Aspose.BarCode automatically inserts the required check digit.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on symbology-specific settings and image output. It uses the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce a Swiss Post International barcode, a common requirement for postal automation and logistics applications. Developers often need to configure dimensions, bar height, and export formats when integrating barcode creation into .NET solutions.
// Prompt: Generate a Swiss Post international PNG from "RM99960501CH" using native check-digit insertion.
// Tags: swisspost, barcode, generation, png, checkdigit, aspnet, aspnet-core, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Swiss Post International barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode image and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostInternationalMail.png");

        // Initialize the barcode generator with Swiss Post Parcel symbology and the data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM99960501CH"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Set the bar height to 40 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 40;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}