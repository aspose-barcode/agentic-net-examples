// Title: Generate RM4SCC Barcode with Empty Bars and Save as PNG
// Description: Demonstrates how to create an RM4SCC barcode, configure it to use unfilled (empty) bars, and export the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.RM4SCC. It shows how to adjust barcode parameters such as XDimension and FilledBars, which are common tasks when customizing barcode appearance for printing or digital display. Developers often need to generate barcodes in various symbologies, tweak visual properties, and save them in image formats like PNG.
// Prompt: Produce an RM4SCC barcode, set FilledBars to false, and save the result as PNG.
// Tags: rm4scc, barcode, generation, filledbars, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an RM4SCC barcode with empty bars and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "RM4SCC_EmptyBars.png");

        // Create a BarcodeGenerator for the RM4SCC symbology with the data "123456".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "123456"))
        {
            // Set the X-dimension (module width) to 4 pixels for better visibility.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure the barcode to use empty (unfilled) bars.
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}