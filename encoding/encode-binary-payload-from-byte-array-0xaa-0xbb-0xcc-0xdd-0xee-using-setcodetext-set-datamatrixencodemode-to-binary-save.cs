// Title: Encode binary data into a DataMatrix barcode and save as PNG
// Description: Demonstrates how to encode a raw byte array as binary data in a DataMatrix barcode using Aspose.BarCode, then save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DataMatrix symbology. It shows the use of BarcodeGenerator, SetCodeText, and the DataMatrix.EncodeMode property to handle binary payloads. Typical scenarios include encoding device identifiers, binary keys, or compact data for inventory and tracking applications. Developers often need to switch between text and binary encoding modes when generating DataMatrix barcodes for various data formats.
// Prompt: Encode binary payload from byte array {0xAA,0xBB,0xCC,0xDD,0xEE} using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a DataMatrix barcode from a binary payload and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Encodes a byte array as binary data in a DataMatrix barcode.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the binary payload to encode.
        byte[] payload = new byte[] { 0xAA, 0xBB, 0xCC, 0xDD, 0xEE };

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix_binary.png");

        // Create a BarcodeGenerator for DataMatrix symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the binary payload as the code text.
            generator.SetCodeText(payload);

            // Configure the DataMatrix encoder to treat the payload as binary data.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}