// Title: Generate Swiss Post Parcel barcode with custom margins
// Description: Demonstrates creating a Swiss Post Parcel domestic barcode using the original identifier and applying a custom margin around the generated image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as X‑dimension, bar height, and padding. It uses the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce a PNG image. Developers often need to customize barcode appearance for printing or integration into documents, and this snippet shows typical steps for setting dimensions, margins, and saving the result.
// Prompt: Generate a Swiss Post Parcel domestic barcode using original identifier and add a custom margin around the image.
// Tags: swisspostparcel, barcode generation, padding, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Swiss Post Parcel domestic barcode with custom margins and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures barcode parameters, saves the image, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "SwissPostDomesticMailWithMargin.png");

        // Initialize the barcode generator with Swiss Post Parcel type and the original identifier
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "98.34.123456.12345678"))
        {
            // Set the X dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the bar height in pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Apply custom padding (margin) of 10 pixels on all sides
            generator.Parameters.Barcode.Padding.Left.Pixels = 10f;
            generator.Parameters.Barcode.Padding.Top.Pixels = 10f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 10f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}