// Title: Generate high‑resolution Code 128 barcode for label printing
// Description: Demonstrates how to configure Aspose.BarCode generator for high‑resolution output suitable for printing labels, setting resolution, module size, bar height, padding, and border.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and related parameter classes to produce printable barcode images. Developers often need to adjust resolution, dimensions, and visual styling for high‑quality label printing, making this a reference for typical label‑printing scenarios.
// Prompt: Adjust generator settings to produce a barcode image suitable for high‑resolution printing on labels.
// Tags: code128, barcode generation, high resolution, png, aspose.barcode, barcodegenerator, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a high‑resolution Code 128 barcode image
/// suitable for printing on labels.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, configures printing‑ready parameters,
    /// and saves the image to the current directory.
    /// </summary>
    static void Main()
    {
        // Define output file path and barcode text
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "highres_label.png");
        string codeText = "HIGHRES123";

        try
        {
            // Initialize the generator with Code128 symbology and the desired text
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Set image resolution to 300 DPI for high‑quality printing
                generator.Parameters.Resolution = 300f;

                // Configure module size (X‑Dimension) to 0.5 mm
                generator.Parameters.Barcode.XDimension.Millimeters = 0.5f;

                // Set bar height appropriate for label size (10 points)
                generator.Parameters.Barcode.BarHeight.Point = 10f;

                // Apply uniform padding of 2 mm on all sides
                generator.Parameters.Barcode.Padding.Left.Millimeters = 2f;
                generator.Parameters.Barcode.Padding.Top.Millimeters = 2f;
                generator.Parameters.Barcode.Padding.Right.Millimeters = 2f;
                generator.Parameters.Barcode.Padding.Bottom.Millimeters = 2f;

                // Enable a thin solid black border around the barcode
                generator.Parameters.Border.Visible = true;
                generator.Parameters.Border.Width.Pixels = 1f;
                generator.Parameters.Border.DashStyle = BorderDashStyle.Solid;
                generator.Parameters.Border.Color = Color.Black;

                // Set foreground (bars) and background colors
                generator.Parameters.Barcode.BarColor = Color.Black;
                generator.Parameters.BackColor = Color.White;

                // Save the generated barcode as a PNG file
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}