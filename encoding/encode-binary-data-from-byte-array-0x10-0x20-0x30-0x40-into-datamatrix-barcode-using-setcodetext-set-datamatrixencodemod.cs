// Title: Encode binary data to DataMatrix barcode and save as PNG
// Description: Demonstrates encoding a byte array as binary data into a DataMatrix barcode using Aspose.BarCode and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on creating DataMatrix symbology with binary encoding. It showcases the use of BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and image export options. Developers working with inventory, serialization, or compact data representation often need to generate DataMatrix barcodes from raw byte streams.
// Prompt: Encode binary data from byte array {0x10,0x20,0x30,0x40} into a DataMatrix barcode using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary encoding, barcode generation, png, aspose.barcode, setcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a DataMatrix barcode from binary data and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, configures binary encoding, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the binary data to encode.
        byte[] data = new byte[] { 0x10, 0x20, 0x30, 0x40 };

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixBinary.png");

        // Create a BarcodeGenerator for DataMatrix symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(data);

            // Configure the DataMatrix encoder to use binary mode.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}