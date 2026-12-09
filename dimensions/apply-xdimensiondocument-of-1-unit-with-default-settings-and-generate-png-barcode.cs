// Title: Generate Code128 PNG barcode with 1 point XDimension
// Description: Demonstrates how to set the XDimension of a Code128 barcode to 1 point and save it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes. Typical scenarios include generating product labels, inventory tags, or any printable barcode where precise module sizing (XDimension) is required. Developers often need to adjust XDimension to control barcode density and ensure scanner compatibility.
// Prompt: Apply XDimension.Document of 1 unit with default settings and generate PNG barcode.
// Tags: code128, xdimension, png, barcode generation, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode, sets its XDimension to 1 point,
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "barcode.png";

        // Initialize the barcode generator with Code128 symbology and sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample"))
        {
            // Set the XDimension (module width) to 1 point.
            generator.Parameters.Barcode.XDimension.Point = 1f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputPath)}");
    }
}