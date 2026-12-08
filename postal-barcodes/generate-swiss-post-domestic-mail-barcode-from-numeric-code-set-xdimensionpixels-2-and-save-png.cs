// Title: Generate Swiss Post Domestic Mail barcode and save as PNG
// Description: Demonstrates creating a Swiss Post Domestic Mail barcode from a numeric string, configuring the X-dimension to 2 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel. Typical use cases include producing Swiss Post domestic mail barcodes for shipping labels, where precise module size control (XDimension) and image output formats like PNG are required. Developers often need to customize barcode dimensions and export them for integration into document workflows.
// Prompt: Generate a Swiss Post Domestic Mail barcode from numeric code, set XDimension.Pixels 2, and save PNG.
// Tags: swisspost, domesticmail, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Swiss Post Domestic Mail barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its X-dimension, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the numeric code to encode in the barcode
        string code = "983412345612345678";

        // Build the full output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostDomesticMail.png");

        // Initialize the barcode generator with Swiss Post Parcel symbology and the provided code
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, code))
        {
            // Set the X-dimension (module width) to 2 pixels for higher resolution
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}