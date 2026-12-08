// Title: Generate PNG barcode with specific size and dotted border
// Description: Demonstrates creating a 300x150 pixel PNG barcode using AutoSizeMode.Interpolation and adding a visible dotted border.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to configure barcode dimensions, auto‑size mode, and border styling with the BarcodeGenerator class. Typical use cases include generating printable barcodes for labels, receipts, or inventory systems where precise image size and visual framing are required. Developers often need to adjust image size, scaling mode, and border appearance when integrating barcodes into UI or document workflows.
// Prompt: Generate a PNG barcode sized to 300 by 150 pixels using AutoSizeMode.Interpolation and a visible dotted border.
// Tags: code128, barcode generation, png, autosizemode, border, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a PNG barcode with a specific size and a dotted border.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, configures size, auto‑size mode, and border, then saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set auto‑size mode to Interpolation for high‑quality scaling
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Define the desired image dimensions (300x150 pixels)
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 150f;

            // Enable a visible border around the barcode
            generator.Parameters.Border.Visible = true;

            // Set border thickness to 2 pixels
            generator.Parameters.Border.Width.Pixels = 2f;

            // Use a dotted dash style for the border
            generator.Parameters.Border.DashStyle = BorderDashStyle.Dot;

            // Set border color to black
            generator.Parameters.Border.Color = Color.Black;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}