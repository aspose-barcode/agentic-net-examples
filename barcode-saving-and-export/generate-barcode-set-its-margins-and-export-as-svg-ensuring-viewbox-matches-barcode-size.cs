// Title: Generate Code39 barcode with custom margins and export to SVG
// Description: Demonstrates creating a Code39 barcode, applying uniform padding, and saving it as an SVG file where the viewBox matches the barcode dimensions.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as padding, colors, and output format using the BarcodeGenerator class. Typical use cases include creating printable barcodes with precise layout control for web or print media. Developers often need to adjust margins and export to vector formats like SVG for scalable rendering.
// Prompt: Generate a barcode, set its margins, and export as SVG ensuring the viewBox matches the barcode size.
// Tags: code39, barcode, margin, svg, aspose.barcode, barcodegenerator, vector-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code39 barcode, sets custom margins, and saves it as an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output folder and ensure it exists
        string outputFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputFolder);

        // Build the full path for the SVG file
        string outputPath = Path.Combine(outputFolder, "barcode.svg");

        // Initialize the barcode generator for Code39 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "12345"))
        {
            // Configure uniform padding (margins) in points
            generator.Parameters.Barcode.Padding.Left.Point = 10f;
            generator.Parameters.Barcode.Padding.Top.Point = 10f;
            generator.Parameters.Barcode.Padding.Right.Point = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 10f;

            // Optional: set foreground (barcode) and background colors
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the barcode as an SVG; the viewBox will match the generated image size
            generator.Save(outputPath, BarCodeImageFormat.Svg);
        }

        // Inform the user where the file was saved
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}