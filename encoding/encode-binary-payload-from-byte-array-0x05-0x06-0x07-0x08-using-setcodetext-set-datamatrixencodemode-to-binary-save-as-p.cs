// Title: Encode binary data into a DataMatrix barcode and save as PNG
// Description: Demonstrates how to encode a byte array as binary data in a DataMatrix barcode using Aspose.BarCode, then save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DataMatrix symbology. It shows how to work with the BarcodeGenerator class, configure DataMatrix.EncodeMode for binary payloads, and output the result in common image formats. Developers creating inventory tags, product serialization, or secure data carriers often need to embed raw binary data in DataMatrix codes.
// Prompt: Encode binary payload from byte array {0x05,0x06,0x07,0x08} using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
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
    static void Main()
    {
        // Define the binary payload to encode.
        byte[] payload = new byte[] { 0x05, 0x06, 0x07, 0x08 };

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixBinary.png");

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