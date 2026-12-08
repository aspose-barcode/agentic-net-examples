// Title: Encode binary data to DataMatrix barcode and save as PNG
// Description: Demonstrates encoding an 8‑byte binary array using DataMatrix barcode in binary mode and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with DataMatrix symbology, set the EncodeMode to Binary, and customize barcode parameters such as X‑dimension and display text. Typical use cases include embedding raw binary payloads (e.g., identifiers, encrypted data) into a DataMatrix symbol for printing or scanning. Developers often need to generate barcodes programmatically, adjust visual settings, and export them to common image formats.
// Prompt: Encode binary data using Binary EncodeMode with an 8‑byte array and save PNG.
// Tags: datamatrix, binary, encode-mode, png, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode from binary data
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates a DataMatrix barcode in binary mode using an 8‑byte array
    /// and writes the resulting PNG file to the current directory.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "binary.png");

        // Define an 8‑byte array containing the binary data to encode.
        byte[] data = new byte[] { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9, 0xF8 };

        // Create a BarcodeGenerator for DataMatrix symbology.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the X‑dimension (module size) to 8 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 8;

            // Assign the binary data as the code text to be encoded.
            gen.SetCodeText(data);

            // Switch the DataMatrix encoding mode to Binary.
            gen.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Provide a human‑readable caption displayed below the barcode.
            gen.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Binary mode";

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}