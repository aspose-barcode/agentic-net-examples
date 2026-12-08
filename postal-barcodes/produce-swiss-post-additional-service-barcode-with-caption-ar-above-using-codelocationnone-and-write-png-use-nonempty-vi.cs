// Title: Generate Swiss Post Additional Service barcode with caption
// Description: Creates a Swiss Post parcel barcode, adds a visible caption "AR" above the barcode, and saves the result as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode generation for Swiss Post parcel barcodes. It showcases the use of BarcodeGenerator, EncodeTypes, and barcode parameters such as XDimension, BarHeight, CodeTextParameters, and Caption settings. Developers working with postal services often need to produce barcodes with custom captions for additional service identification; this snippet provides a clear pattern for those scenarios.
// Prompt: Produce a Swiss Post Additional Service barcode with caption "AR" above, using CodeLocation.None, and write PNG. Use a nonempty visible caption.
// Tags: swisspost, barcode, generation, png, caption, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Swiss Post parcel barcode with a custom caption and save it as a PNG file.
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

        // Initialize the barcode generator for Swiss Post parcel type with the required data.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "0327"))
        {
            // Set the module (X) dimension and bar height in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Hide the encoded text (code text) from being displayed on the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the caption that appears above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;          // Make the caption visible.
            generator.Parameters.CaptionAbove.Text = "AR";            // Set caption text.
            generator.Parameters.CaptionAbove.Font.Size.Point = 24f; // Set font size.
            generator.Parameters.CaptionAbove.Font.Style = FontStyle.Bold; // Use bold style.

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}