// Title: Generate Code39Extended Barcode and Save as PNG
// Description: Creates a Code39Extended (full ASCII) barcode with custom dimensions and saves it as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It shows how to configure barcode parameters such as XDimension and BarHeight for Code39FullASCII symbology, then export the result to a PNG file. Developers working on inventory, shipping labels, or product tracking often need to programmatically create barcodes with specific size requirements, and this snippet illustrates the typical workflow with Aspose.BarCode APIs.
// Prompt: Produce a Code39Extended barcode, set XDimension 5, BarHeight 40, then save PNG.
// Tags: code39, barcode, generation, png, aspose.barcode, xdimension, barheight, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Code39Extended (full ASCII) barcode,
/// customize its dimensions, and save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the file name for the generated barcode image.
        string outputPath = "code39.png";

        // Create a BarcodeGenerator for Code39FullASCII (Code39Extended) with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
        {
            // Set the X-dimension (module width) to 5 points.
            generator.Parameters.Barcode.XDimension.Point = 5f;

            // Set the barcode bar height to 40 points.
            generator.Parameters.Barcode.BarHeight.Point = 40f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}