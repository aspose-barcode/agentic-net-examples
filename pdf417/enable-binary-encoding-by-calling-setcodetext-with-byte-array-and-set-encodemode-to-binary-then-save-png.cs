// Title: Generate DataMatrix barcode with binary data
// Description: Demonstrates how to encode raw binary data into a DataMatrix barcode using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on binary encoding for 2‑D symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to embed arbitrary byte arrays into a DataMatrix symbol. Developers commonly need to create machine‑readable tags for product serialization, inventory tracking, or data payloads that require exact binary representation.
// Prompt: Enable binary encoding by calling SetCodeText with byte array and set EncodeMode to Binary, then save PNG.
// Tags: datamatrix, binary encoding, barcode generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that creates a DataMatrix barcode from binary data and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a DataMatrix barcode using binary encoding and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define the raw binary payload to be encoded.
        byte[] data = { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Build the full path for the output PNG file in the system's temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "BinaryDataMatrix.png");

        // Create a barcode generator configured for the DataMatrix symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Assign the binary data as the code text; this overload accepts a byte array.
            generator.SetCodeText(data);

            // Switch the DataMatrix encoding mode to Binary to ensure raw bytes are encoded directly.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Optionally increase the module (pixel) size for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Persist the generated barcode as a PNG image at the specified location.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}