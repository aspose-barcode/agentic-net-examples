// Title: Create Swiss Post Additional Service barcode with caption and save as PNG
// Description: Generates a Swiss Post Additional Service barcode for code 0328, adds a visible caption "eAR" above the barcode, and saves the image as a PNG file.
// Category-Description: This example demonstrates barcode generation using Aspose.BarCode, focusing on the BarcodeGenerator class with EncodeTypes.SwissPostParcel. It shows how to customize barcode dimensions, hide the default code text, add a custom caption, and export the result to PNG. Developers creating shipping labels, parcel tracking codes, or any Swiss Post related barcodes will find these patterns useful for tailoring appearance and output format.
// Prompt: Create a Swiss Post Additional Service barcode for code 0328, add caption "eAR" above, and save PNG. Use a nonempty visible caption.
// Tags: swisspost, additionalservice, barcode, generation, png, caption, aspose.barcode, encode-types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Swiss Post Additional Service barcode,
/// add a custom caption above it, and save the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures visual settings,
    /// and writes the PNG file to the current directory.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostAdditionalService_eAR.png");

        // Initialize the barcode generator for Swiss Post Parcel with the specific code "0328".
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "0328"))
        {
            // Set barcode visual parameters: module size and bar height.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.BarHeight.Pixels = 40;

            // Hide the default code text that would appear below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the caption that appears above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;               // Make the caption visible.
            generator.Parameters.CaptionAbove.Text = "eAR";                // Set caption text.
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Center; // Center align the caption.
            generator.Parameters.CaptionAbove.Font.FamilyName = "Helvetica";   // Choose font family.
            generator.Parameters.CaptionAbove.Font.Size.Point = 24f;          // Set font size.

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}