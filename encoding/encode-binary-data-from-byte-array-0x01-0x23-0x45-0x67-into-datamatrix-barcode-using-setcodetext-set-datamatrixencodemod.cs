// Title: Encode binary data to DataMatrix barcode and save as PNG
// Description: Demonstrates how to encode a byte array as binary data into a DataMatrix barcode using Aspose.BarCode, then save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with DataMatrix symbology. It shows how to set the code text from a byte array, configure DataMatrix.EncodeMode to Binary, and export the barcode to a PNG image. Developers working with high‑density 2‑D barcodes for encoding binary payloads can use these APIs for inventory, tracking, or data‑matrix applications.
// Prompt: Encode binary data from byte array {0x01,0x23,0x45,0x67} into a DataMatrix barcode using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates encoding binary data into a DataMatrix barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory inside the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixExample");
        // Ensure the directory exists
        Directory.CreateDirectory(outputDir);
        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "DataMatrixBinary.png");

        // Binary data to be encoded into the barcode
        byte[] data = new byte[] { 0x01, 0x23, 0x45, 0x67 };

        // Initialize the barcode generator for DataMatrix symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the code text using the binary byte array
            generator.SetCodeText(data);
            // Configure the DataMatrix encoder to treat the input as binary data
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}