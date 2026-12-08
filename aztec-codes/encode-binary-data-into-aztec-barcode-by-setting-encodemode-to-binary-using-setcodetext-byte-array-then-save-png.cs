// Title: Encode binary data into an Aztec barcode and save as PNG
// Description: Demonstrates how to generate an Aztec barcode from a byte array by setting the encode mode to binary, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Aztec symbology. It showcases the use of BarcodeGenerator, EncodeTypes, AztecEncodeMode, and BarCodeImageFormat classes to encode binary data. Developers often need to embed raw binary payloads in barcodes for compact data storage or transmission, and this snippet illustrates the typical steps required.
// Prompt: Encode binary data into Aztec barcode by setting EncodeMode to Binary, using SetCodeText byte array, then save PNG.
// Tags: aztec, binary, barcode, generation, png, aspose.barcode, encode-mode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Aztec barcode from binary data and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the binary payload to encode in the barcode.
        byte[] binaryData = new byte[] { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Determine a temporary file path for the resulting PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "aztec_binary.png");

        // Create a barcode generator for Aztec symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(binaryData);

            // Configure the generator to treat the data as binary.
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.Binary;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}