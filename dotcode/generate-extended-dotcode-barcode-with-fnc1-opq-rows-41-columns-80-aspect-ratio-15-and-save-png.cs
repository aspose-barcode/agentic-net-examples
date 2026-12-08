// Title: Generate Extended DotCode Barcode with FNC1 and Custom Layout
// Description: Demonstrates how to create an Extended DotCode barcode, embed the FNC1 character, configure rows, columns, and aspect ratio, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.DotCode. It covers setting DotCodeEncodeMode, adjusting layout parameters (rows, columns, aspect ratio), and exporting to common image formats. Developers working with 2D barcodes, especially DotCode, often need to customize encoding modes and visual dimensions for integration into packaging, logistics, or inventory systems.
// Prompt: Generate an Extended DotCode barcode with FNC1, 'OPQ', rows 41, columns 80, aspect ratio 1.5, and save PNG.
// Tags: dotcode, extended, fnc1, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an Extended DotCode barcode with FNC1, custom layout, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        try
        {
            // Initialize the barcode generator for DotCode with an empty initial code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, string.Empty))
            {
                // ------------------------------------------------------------
                // Configure encoding mode and embed the FNC1 character (ASCII 29)
                // ------------------------------------------------------------
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
                generator.CodeText = ((char)29).ToString() + "OPQ";

                // ------------------------------------------------------------
                // Set the visual layout: number of rows and columns
                // ------------------------------------------------------------
                generator.Parameters.Barcode.DotCode.Rows = 41;
                generator.Parameters.Barcode.DotCode.Columns = 80;

                // ------------------------------------------------------------
                // Adjust the aspect ratio to control the barcode's shape
                // ------------------------------------------------------------
                generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

                // ------------------------------------------------------------
                // Save the generated barcode as a PNG image to the specified path
                // ------------------------------------------------------------
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"DotCode barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}