// Title: Generate Australia Post barcode with custom dimensions and encoding
// Description: Demonstrates creating an Australia Post barcode, setting XDimension and BarHeight, using the "Other" encoding table, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as size and encoding via the BarcodeGenerator class. Typical use cases include generating postal barcodes for shipping labels or tracking, where developers need precise control over dimensions and encoding tables. The snippet showcases common API classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, useful for developers working with barcode creation in .NET.
// Prompt: Generate an Australia Post barcode with XDimension.Pixels 5, BarHeight.Pixels 250, using Other encoding, and save PNG.
// Tags: australia post, barcode, generation, png, aspose.barcode, xdimension, barheight, encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an Australia Post barcode with custom dimensions
/// and encoding, then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPostOther.png");

        // Create a BarcodeGenerator for the Australia Post symbology with a sample postal code.
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567"))
        {
            // Set the X-dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Set the barcode bar height to 250 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 250f;

            // Use the "Other" encoding table for Australian Post barcodes.
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.Other;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}