// Title: Generate GS1 Composite barcode with mixed data and disable GS1-only encoding
// Description: Demonstrates disabling the AllowOnlyGS1Encoding flag for a GS1 Composite barcode, encoding a mixed data string, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbology. It shows how to configure barcode parameters such as AllowOnlyGS1Encoding, encode complex data strings, and export the barcode to common image formats. Developers working with GS1 barcodes often need to customize encoding rules and generate raster images for integration into applications.
// Prompt: Disable AllowOnlyGS1Encoding for GS1 Composite barcode and encode mixed data "|123ABC(10)456" then save PNG.
// Tags: gs1 composite, barcode generation, encoding settings, png output, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a GS1 Composite barcode, disables GS1‑only encoding,
/// encodes a mixed data string, and saves the barcode as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "gs1composite.png";

        // Define the barcode data, including a GS1 Application Identifier and mixed data.
        string codeText = "(01)01234567890128|123ABC(10)456";

        // Create a BarcodeGenerator for the GS1 Composite symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Disable the restriction that forces all data to be GS1‑compliant.
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}