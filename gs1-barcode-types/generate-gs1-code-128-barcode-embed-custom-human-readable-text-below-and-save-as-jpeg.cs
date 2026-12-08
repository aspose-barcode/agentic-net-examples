// Title: Generate GS1 Code 128 barcode with custom caption and save as JPEG
// Description: Demonstrates creating a GS1 Code 128 barcode, adding a custom human‑readable caption below the barcode, and exporting the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1Code128, configure X‑dimension, caption settings, and image format. Typical use cases include product labeling, inventory management, and retail applications where GS1 standards are required. Developers often need to customize human‑readable text and output formats, making this pattern a common reference for similar scenarios.
// Prompt: Generate a GS1 Code 128 barcode, embed custom human‑readable text below, and save as JPEG.
// Tags: gs1,code128,barcode,generation,caption,jpeg,aspose.barcode,aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a GS1 Code 128 barcode with a custom caption
/// and saves the result as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures visual parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Gs1Code128.jpg");

        // GS1 Code 128 data string (Application Identifier 01 with a 14‑digit GTIN).
        string gs1Data = "(01)12345678901231";

        // Initialize the barcode generator with the GS1 Code 128 symbology and data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, gs1Data))
        {
            // Set the module (X‑dimension) size to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable and configure a custom caption displayed below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Custom Product Text";
            generator.Parameters.CaptionBelow.Font.FamilyName = "Helvetica";
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Position the barcode's own code text below the bars (optional).
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}