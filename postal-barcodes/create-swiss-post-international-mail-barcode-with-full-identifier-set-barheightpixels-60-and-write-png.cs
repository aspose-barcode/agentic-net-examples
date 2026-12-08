// Title: Generate Swiss Post International Mail Barcode and Save as PNG
// Description: Demonstrates how to create a Swiss Post International Mail barcode with a full identifier, set a custom bar height, and export the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with EncodeTypes.SwissPostParcel. Typical use cases include generating postal barcodes for shipping labels, where developers need to customize dimensions and output formats such as PNG. The snippet shows creating the output folder, configuring barcode parameters, and saving the result, which are common steps in barcode automation workflows.
// Prompt: Create a Swiss Post International Mail barcode with full identifier, set BarHeight.Pixels 60, and write PNG.
// Tags: barcode generation, swisspost, internationalmail, barheight, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Swiss Post International Mail barcode,
/// configures its height, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDirectory = Path.Combine(Path.GetTempPath(), "AsposeBarCodeOutput");
        Directory.CreateDirectory(outputDirectory);

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDirectory, "SwissPostInternationalMail.png");

        // Full identifier required for the Swiss Post International Mail barcode.
        string fullIdentifier = "RM999605013CH";

        // Create a barcode generator for the Swiss Post Parcel symbology using the identifier.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, fullIdentifier))
        {
            // Set the bar height to 60 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 60f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}