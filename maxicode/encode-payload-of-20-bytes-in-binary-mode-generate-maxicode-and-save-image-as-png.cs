// Title: Generate MaxiCode barcode in Binary mode and save as PNG
// Description: This example encodes a 20‑byte payload using MaxiCode's binary mode, creates the barcode, and writes it to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for MaxiCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCodeEncodeMode to produce machine‑readable barcodes, a common requirement in logistics and shipping applications where compact data encoding is needed. Developers can adapt this pattern for other symbologies and output formats.
// Prompt: Encode a payload of 20 bytes in Binary mode, generate the MaxiCode, and save the image as PNG.
// Tags: maxicode, binary, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MaxiCode barcode in binary mode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and handles any errors.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeBinary.png");

        // Prepare a 20‑byte payload with incremental values (0‑19).
        byte[] payload = new byte[20];
        for (int i = 0; i < payload.Length; i++)
        {
            payload[i] = (byte)i;
        }

        try
        {
            // Initialize the barcode generator for MaxiCode symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode))
            {
                // Set the binary payload as the code text.
                generator.SetCodeText(payload);

                // Configure the generator to use Binary encode mode for MaxiCode.
                generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Binary;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"MaxiCode barcode saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}