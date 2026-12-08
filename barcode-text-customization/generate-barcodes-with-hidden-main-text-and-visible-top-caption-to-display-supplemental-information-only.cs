// Title: Generate Code128 barcode with hidden main text and top caption
// Description: This example shows how to create a Code128 barcode, hide its main text, and display a supplemental caption above the barcode.
// Category-Description: Demonstrates Aspose.BarCode generation features such as BarcodeGenerator, EncodeTypes, CodeLocation, and CaptionAbove. Common scenarios include adding supplemental information, branding, or instructions without cluttering the barcode itself. Developers use these APIs to customize barcode appearance for print and digital media.
// Prompt: Generate barcodes with hidden main text and visible top caption to display supplemental information only.
// Tags: code128, barcode, hidden text, caption, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with hidden main text and a visible top caption.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures text visibility, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for Code128 with the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Hide the main barcode text (the encoded value)
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the caption that appears above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Supplemental Info";
            generator.Parameters.CaptionAbove.Font.FamilyName = "Arial";
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;
            generator.Parameters.CaptionAbove.TextColor = Aspose.Drawing.Color.Blue;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}