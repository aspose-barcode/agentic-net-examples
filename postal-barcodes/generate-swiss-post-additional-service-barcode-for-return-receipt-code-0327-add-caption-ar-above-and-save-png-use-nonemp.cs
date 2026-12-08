// Title: Generate Swiss Post Additional Service Barcode with Caption
// Description: Creates a Swiss Post Additional Service barcode for return receipt code 0327, adds a visible caption "AR" above the barcode, and saves it as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation for shipping and logistics scenarios. It uses the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce Swiss Post Additional Service symbols, configures visual properties such as X‑dimension, bar height, and caption settings, and saves the result in PNG format. Developers often need to generate printable barcodes for parcels, returns, and service codes, making this pattern a common reference for barcode creation, customization, and export.
// Prompt: Generate a Swiss Post Additional Service barcode for Return receipt code 0327, add caption "AR" above, and save PNG. Use a nonempty visible caption.
// Tags: barcode, swisspost, additionalservice, caption, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Swiss Post Additional Service barcode with a caption and save it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostAdditionalService.png");

        // Initialize the barcode generator for Swiss Post Parcel type with the return receipt code "0327".
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "0327"))
        {
            // Set the X‑dimension (module width) and bar height in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Hide the encoded text beneath the barcode (not needed for this service code).
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Enable and configure the caption that appears above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "AR";
            generator.Parameters.CaptionAbove.Font.Size.Pixels = 24f;
            generator.Parameters.CaptionAbove.Font.Style = FontStyle.Bold;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}