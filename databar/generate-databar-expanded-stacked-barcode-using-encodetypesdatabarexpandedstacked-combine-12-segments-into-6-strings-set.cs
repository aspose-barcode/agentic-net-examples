// Title: Generate DataBar Expanded Stacked barcode with combined segments and custom columns
// Description: Demonstrates how to create a GS1 DataBar Expanded Stacked barcode by merging 12 data segments into 6 strings, setting three columns, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.DatabarExpandedStacked. It shows how to configure DataBar parameters such as column count and GS1 encoding, combine input data, and export the barcode to common image formats. Developers working with retail, logistics, or inventory systems often need to generate DataBar barcodes for product identification and scanning.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, combine 12 segments into 6 strings, set Columns 3, save PNG.
// Tags: databar, expanded stacked, barcode generation, png, aspnet, aspose.barcode, encode types, columns

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a DataBar Expanded Stacked barcode,
/// combines input segments, configures barcode parameters, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpandedStacked.png");

        // Prepare 12 individual data segments.
        string[] segments = new string[]
        {
            "AB","CD","EF","GH","IJ","KL","MN","OP","QR","ST","UV","WX"
        };

        // Combine each pair of segments into a single string, resulting in 6 combined strings.
        string[] combined = new string[6];
        for (int i = 0; i < 6; i++)
        {
            combined[i] = segments[i * 2] + segments[i * 2 + 1];
        }

        // Join the combined strings with spaces to form the final barcode text.
        string codeText = string.Join(" ", combined);

        // Initialize the barcode generator with the desired symbology and text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, codeText))
        {
            // Configure DataBar-specific parameters.
            generator.Parameters.Barcode.DataBar.AllowOnlyGS1Encoding = false; // Allow non‑GS1 data.
            generator.Parameters.Barcode.DataBar.Columns = 3;                 // Set the number of columns.

            // Set visual appearance: black bars on a white background.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}