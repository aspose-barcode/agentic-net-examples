// Title: Generate Code39Extended Barcode with Custom Settings and Save as PNG
// Description: Demonstrates how to create a Code39Extended (full ASCII) barcode, disable filled bars, set a wide‑narrow ratio of 9, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class and its Parameters.Barcode settings. Typical use cases include customizing barcode appearance for printing or digital display, such as adjusting bar fill, wide‑narrow ratio, or symbology. Developers often need to configure these properties before saving the barcode in various image formats.
// Prompt: Create a Code39Extended barcode, disable FilledBars, set WideNarrowRatio 9, and save PNG.
// Tags: code39,fullascii,barcode,generation,filledbars,widenarrowratio,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code39Extended barcode with specific visual settings
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39Extended.png");

        // Create a BarcodeGenerator for the Code39FullASCII (Code39Extended) symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
        {
            // Disable filled bars to produce hollow (unfilled) bars.
            generator.Parameters.Barcode.FilledBars = false;

            // Set the wide‑narrow ratio to 9, defining the proportion between wide and narrow bars.
            generator.Parameters.Barcode.WideNarrowRatio = 9;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}