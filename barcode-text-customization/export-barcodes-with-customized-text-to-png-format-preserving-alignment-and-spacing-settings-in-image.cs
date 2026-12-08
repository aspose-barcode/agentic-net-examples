// Title: Export PDF417 barcode with custom text to PNG
// Description: Demonstrates generating a PDF417 barcode, customizing the displayed text, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation and image export category. It showcases how to use the BarcodeGenerator class together with EncodeTypes, CodeTextParameters, and BarCodeImageFormat to create barcodes, adjust text placement, alignment, spacing, and font settings, and export the result to common image formats. Developers often need such patterns when integrating barcode creation into reporting, labeling, or document automation solutions.
// Prompt: Export barcodes with customized text to PNG format, preserving alignment and spacing settings in the image.
// Tags: pdf417, barcode, export, png, customization, text-alignment, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Sample program that generates a PDF417 barcode with customized text and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Prepare output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "CustomTextBarcode.png");

        // Create a barcode generator for PDF417 with the desired data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample Barcode Text"))
        {
            // Set the module (pixel) size of the barcode
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the appearance of the human‑readable text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below; // place text below the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center; // center horizontally
            generator.Parameters.Barcode.CodeTextParameters.Space.Point = 10f; // space between barcode and text

            // Use manual font settings for the text
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f; // set font size

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}