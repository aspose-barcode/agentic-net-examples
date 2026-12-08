// Title: Generate Swiss Post International Mail Barcode and Save as PNG
// Description: This example creates a Swiss Post International Mail barcode with a specific identifier, sets the X-dimension to 2 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation for Swiss Post symbology. It uses the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce barcodes, a common task for logistics and mailing applications. Developers often need to customize barcode dimensions and export them to image formats like PNG for integration into documents or web services.
// Prompt: Create a Swiss Post International Mail barcode with identifier "RM999605013CH", set XDimension.Pixels 2, and write PNG.
// Tags: barcode, swisspost, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Swiss Post International Mail barcode and save it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its dimensions, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "SwissPostInternationalMail.png");

        // Initialize the barcode generator with Swiss Post Parcel symbology and the required identifier.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM999605013CH"))
        {
            // Set the X-dimension of the barcode to 2 pixels for finer resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}