// Title: Set Bottom Caption Padding for DataMatrix Barcode
// Description: Demonstrates how to add a bottom caption to a DataMatrix barcode and set its padding to 8 pixels, creating visual separation from the symbol.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode captions using the BarcodeGenerator class. Typical use cases include adding descriptive text below barcodes for printing labels or receipts. Developers often need to adjust caption visibility, text, font, and padding to meet layout requirements.
// Prompt: Set bottom caption padding to 8 pixels for DataMatrix barcodes to create visual separation from the symbol.
// Tags: datamatrix, caption, padding, barcode generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a DataMatrix barcode with a visible bottom caption and custom padding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode,
    /// sets caption properties, saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixExample");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "DataMatrixWithBottomCaption.png");

        // Initialize the barcode generator for DataMatrix with the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "123456789"))
        {
            // Enable the bottom caption and assign its text
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";

            // Apply an 8‑pixel bottom padding to separate the caption from the symbol
            generator.Parameters.CaptionBelow.Padding.Bottom.Pixels = 8;

            // Optionally set the caption font size
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Render and save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}