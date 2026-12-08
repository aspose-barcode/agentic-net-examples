// Title: Generate Code128 Barcode and Save as PNG
// Description: Demonstrates how to create a Code128 barcode with an alphanumeric payload using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcodes. Typical use cases include creating product labels, shipping tags, or inventory codes where Code128 symbology is required. Developers often need to set the barcode type, provide text, and export the image in a desired format.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.Code128, provide alphanumeric payload, and save the generated image.
// Tags: code128, barcode generation, png, aspose.barcode, encode types, image export

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with an alphanumeric payload
/// and saves it as a PNG file using the Aspose.BarCode library.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputFile = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Ensure the target directory exists.
        string directory = Path.GetDirectoryName(outputFile);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a BarcodeGenerator for Code128 with an empty initial text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, string.Empty))
        {
            // Explicitly set the barcode type (redundant but clarifies intent).
            generator.BarcodeType = EncodeTypes.Code128;

            // Assign the alphanumeric payload using UTF-8 encoding.
            generator.SetCodeText("ABC123XYZ", Encoding.UTF8);

            // Save the generated barcode image as a PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}