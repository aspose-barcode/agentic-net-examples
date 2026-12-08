// Title: Generate DataBar Expanded Barcode with 2D Composite Component and Save as PNG
// Description: This example creates a DataBar Expanded barcode, enables the 2‑D composite component, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the DataBar Expanded symbology. It shows how to configure the DataBar parameters, specifically the Is2DCompositeComponent flag, and export the result to a PNG image. Developers working with retail or GS1 barcodes often need to produce DataBar Expanded barcodes with composite components for packaging and scanning applications.
// Prompt: Generate DataBar Expanded barcode using EncodeTypes.DatabarExpanded, set Is2DCompositeComponent true, save PNG.
// Tags: databar, databar expanded, barcode generation, png, aspose.barcode, is2dcompositecomponent, encode types, barcode symbology

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Expanded barcode with a 2‑D composite component and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory to store the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG output.
        string outputPath = Path.Combine(outputDir, "DatabarExpanded_2DComponent.png");

        // Initialize the barcode generator with the DataBar Expanded symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231"))
        {
            // Enable the 2‑D composite component for the DataBar barcode.
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = true;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}