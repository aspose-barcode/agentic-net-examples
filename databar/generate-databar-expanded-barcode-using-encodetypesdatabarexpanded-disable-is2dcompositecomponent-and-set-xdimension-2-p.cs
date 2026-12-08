// Title: Generate DataBar Expanded barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded barcode using Aspose.BarCode, disabling the 2‑D composite component, setting X‑dimension to 2 pixels, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and DataBar options. It uses the BarcodeGenerator class with EncodeTypes.DatabarExpanded to produce high‑density linear barcodes, a common requirement for retail and GS1 applications where developers need precise control over barcode appearance and output format.
// Prompt: Generate DataBar Expanded barcode using EncodeTypes.DatabarExpanded, disable Is2DCompositeComponent and set XDimension 2 pixels, save PNG.
// Tags: databar expanded, barcode generation, png output, aspose.barcode, xdimension, is2dcompositecomponent

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataBar Expanded barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a BarcodeGenerator, configures XDimension and composite component settings,
    /// saves the barcode to a temporary PNG file, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the generated PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "DatabarExpanded.png");

        // Initialize the barcode generator with the DataBar Expanded symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Disable the 2‑D composite component for this DataBar barcode.
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = false;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}