// Title: Generate Australia Post FCC 11 barcode as PNG
// Description: This example creates an Australia Post barcode using a valid FCC 11 payload with an eight‑digit sorting code and saves it as a PNG image.
// Category-Description: Shows how to use Aspose.BarCode to generate Australia Post barcodes. It covers configuring barcode parameters such as X‑dimension, bar height, and the native AustralianPost.EncodingTable. Developers working with postal barcode generation can reference this pattern for creating PNG outputs in automated workflows.
// Prompt: Generate an Australia Post PNG from a valid FCC 11 payload with an eight-digit sorting code and the native AustralianPost.EncodingTable setting.
// Tags: australia post, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Australia Post barcode (FCC 11) and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "AustraliaPostFCC11.png");

        // FCC 11 payload: 2‑digit FCC identifier followed by an 8‑digit sorting code (no customer information).
        string codeText = "1101234567";

        // Initialize the barcode generator for the Australia Post symbology with the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set visual parameters: X‑dimension (module width) and bar height in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Apply the native AustralianPost encoding table (CTable is the default).
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved.
        Console.WriteLine($"Australia Post barcode saved to: {outputPath}");
    }
}