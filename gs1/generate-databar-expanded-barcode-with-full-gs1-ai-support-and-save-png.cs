// Title: Generate DataBar Expanded Barcode with GS1 AI Support and Save as PNG
// Description: This example creates a DataBar Expanded barcode that fully supports GS1 Application Identifiers and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for GS1-compliant DataBar Expanded symbology. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure GS1 encoding, set image dimensions, and export the barcode. Developers working with retail, logistics, or inventory systems often need to generate GS1 barcodes for product identification and tracking.
// Prompt: Generate a DataBar Expanded barcode with full GS1 AI support and save PNG.
// Tags: databar expanded,gs1,barcode generation,png,aspose.barcode,encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataBar Expanded barcode with full GS1 AI support
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpanded.png");

        // GS1-formatted data string containing Application Identifiers (01, 21, 10, 30).
        string gs1CodeText = "(01)12345678901231(21)ABC123(10)BATCH01(30)500";

        // Initialize the barcode generator for DataBar Expanded symbology with the GS1 data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, gs1CodeText))
        {
            // Enforce GS1 encoding rules for the DataBar symbology.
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