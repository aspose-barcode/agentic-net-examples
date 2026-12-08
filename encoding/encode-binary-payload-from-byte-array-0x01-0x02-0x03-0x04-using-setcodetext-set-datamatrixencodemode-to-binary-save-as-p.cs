// Title: Encode binary data into a DataMatrix barcode and save as PNG
// Description: Demonstrates how to encode a small binary payload into a DataMatrix barcode using Aspose.BarCode, setting the encode mode to Binary, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology. It shows the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to create barcodes from binary data. Developers often need to embed raw byte streams in barcodes for inventory, tracking, or data‑matrix applications, and this snippet illustrates the typical steps: initializing the generator, configuring encoding options, and exporting the image.
// Prompt: Encode binary payload from byte array {0x01,0x02,0x03,0x04} using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding a binary payload into a DataMatrix barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixBinary.png");

        // Define the binary payload to be encoded
        byte[] payload = new byte[] { 0x01, 0x02, 0x03, 0x04 };

        // Initialize the barcode generator for DataMatrix symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the code text using the binary payload
            generator.SetCodeText(payload);

            // Configure the DataMatrix encode mode to treat the payload as binary data
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}