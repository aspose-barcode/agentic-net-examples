// Title: Generate MaxiCode barcode (Mode 3) and save as PNG
// Description: This example demonstrates how to create a MaxiCode barcode using mode 3 with Aspose.BarCode and save it as a PNG image.
// Category-Description: Aspose.BarCode examples for complex barcode generation, focusing on MaxiCode symbology. Shows how to use ComplexBarcodeGenerator with MaxiCodeCodetextMode3, configure postal code, country code, service category, and secondary message, then save the barcode image. Useful for developers needing to generate shipping labels or logistics barcodes in .NET applications.
// Prompt: Generate a MaxiCode barcode using mode 3 and save the image as PNG file.
// Tags: maxicode, mode3, barcode generation, png, aspose.barcode, complexbarcode, .net

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode (mode 3) and saving it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a MaxiCode barcode with specified data and writes the PNG file to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode3.png");

        // Build the MaxiCode codetext for mode 3, setting required fields such as postal code,
        // country code, service category, and an optional second message.
        var maxiCodeCodetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",
            CountryCode = 56,
            ServiceCategory = 999,
            SecondMessage = new MaxiCodeStandardSecondMessage
            {
                Message = "Second message"
            }
        };

        // Use ComplexBarcodeGenerator to create the barcode image from the codetext
        // and save it directly to the specified PNG file.
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}