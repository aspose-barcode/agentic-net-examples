// Title: Generate Code128 Barcode Using EncodeTypes.TryParse
// Description: Demonstrates how to obtain a Code128 encode type via reflection, generate a barcode, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to work with EncodeTypes and BarcodeGenerator to create barcodes. Developers often need to dynamically select symbologies, configure barcode parameters, and export images in various formats. The snippet shows typical usage of EncodeTypes, BaseEncodeType, BarcodeGenerator, and BarCodeImageFormat for common barcode creation tasks.
// Prompt: TryParse "Code128" using EncodeTypes.TryParse, set the resulting type, generate the barcode, and write the image file.
// Tags: code128, barcode, generation, encode types, aspnet, png, aspose.barcode

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode by parsing the symbology name,
/// configuring dimensions, and saving the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Retrieves the encode type for Code128,
    /// creates a barcode with sample text, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the symbology name we want to use.
        string symbologyName = "Code128";

        // Use reflection to locate the corresponding field in EncodeTypes.
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            // Inform the user if the requested symbology does not exist.
            Console.WriteLine($"Symbology '{symbologyName}' not found.");
            return;
        }

        // Retrieve the BaseEncodeType value from the field.
        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Sample data to encode in the barcode.
        string codeText = "Aspose1234";

        // Determine the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create the barcode generator with the selected encode type and text.
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Adjust the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Notify the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}