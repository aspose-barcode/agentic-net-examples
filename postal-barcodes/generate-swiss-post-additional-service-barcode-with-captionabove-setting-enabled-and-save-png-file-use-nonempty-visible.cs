// Title: Generate Swiss Post Additional Service barcode with caption above
// Description: Demonstrates creating a Swiss Post Additional Service barcode, adding a visible caption above the barcode, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode dimensions, hide the default code text, and use the CaptionAbove feature. Developers commonly use these APIs (BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and caption parameters) to produce custom barcodes for shipping labels, invoices, and other documents where additional textual information is required.
// Prompt: Generate a Swiss Post Additional Service barcode with CaptionAbove setting enabled and save the PNG file. Use a nonempty visible caption.
// Tags: swisspost, barcode-generation, png, barcodegenerator, encode-types, caption

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Swiss Post Additional Service barcode with a caption displayed above the barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostAdditionalService.png");

        // Initialize the barcode generator for Swiss Post Parcel symbology with the required data.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "0327"))
        {
            // Set basic barcode dimensions (module size and bar height).
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Hide the automatic code text because a custom caption will be used instead.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Enable and configure the caption that appears above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "AR";                     // Non‑empty visible caption.
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Left;
            generator.Parameters.CaptionAbove.Font.Size.Pixels = 24f;
            generator.Parameters.CaptionAbove.Font.Style = FontStyle.Bold;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}