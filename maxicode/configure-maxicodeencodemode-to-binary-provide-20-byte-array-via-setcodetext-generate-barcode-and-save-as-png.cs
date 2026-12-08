// Title: Generate MaxiCode Barcode in Binary Mode and Save as PNG
// Description: This example creates a MaxiCode barcode using binary encoding, fills it with a 20‑byte array, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for MaxiCode symbology, focusing on binary encoding via the MaxiCodeEncodeMode property. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, typical for developers needing to embed binary data in MaxiCode barcodes for logistics and tracking applications. It serves as a reference for creating and exporting barcodes in image formats.
// Prompt: Configure MaxiCodeEncodeMode to Binary, provide a 20‑byte array via SetCodeText, generate the barcode, and save as PNG.
// Tags: maxicode, binary encoding, barcode generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a MaxiCode barcode in binary mode and save it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a 20‑byte data array, configures the barcode generator,
    /// encodes the data in binary mode, and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        try
        {
            // Prepare a 20‑byte array with sample data (values 1 to 20).
            byte[] data = new byte[20];
            for (int i = 0; i < data.Length; i++)
                data[i] = (byte)(i + 1);

            // Initialize the barcode generator for MaxiCode symbology.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode))
            {
                // Assign the binary data to the barcode.
                generator.SetCodeText(data);

                // Set the encoding mode to Binary.
                generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Binary;

                // Save the generated barcode as a PNG image.
                generator.Save("maxicode_binary.png", BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was generated successfully.
            Console.WriteLine("MaxiCode barcode generated successfully.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}