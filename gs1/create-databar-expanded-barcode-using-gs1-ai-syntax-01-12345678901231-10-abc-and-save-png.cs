// Title: Generate DataBar Expanded barcode with GS1 AI syntax and save as PNG
// Description: Demonstrates creating a DataBar Expanded (GS1 DataBar) barcode using the GS1 AI format "(01)12345678901231(10)ABC" and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarExpanded. It shows configuring GS1 encoding, adjusting X-dimension, and exporting the barcode to a PNG file—common tasks for developers integrating barcode creation into .NET applications.
// Prompt: Create DataBar Expanded barcode using GS1 AI syntax "(01)12345678901231(10)ABC" and save PNG.
// Tags: databarexpanded, gs1, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DataBar Expanded barcode with GS1 AI syntax and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataBarExpanded.png");

        // Initialize the barcode generator for DataBar Expanded symbology with the GS1 AI data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231(10)ABC"))
        {
            // Enforce GS1 encoding rules for DataBar symbology.
            generator.Parameters.Barcode.DataBar.AllowOnlyGS1Encoding = true;

            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataBar Expanded barcode saved to: {outputPath}");
    }
}