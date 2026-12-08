// Title: Generate Interleaved 2 of 5 barcode from ASCII digits and save as PNG
// Description: This example creates an Interleaved2of5 barcode using the ASCII byte representation of the string "12345678" and writes the image to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Interleaved 2 of 5 symbology. The example uses EncodeTypes, BarcodeGenerator, and BarCodeImageFormat classes to encode data, configure the barcode, and export it as an image. Typical scenarios include generating machine‑readable codes for inventory, shipping, and retail applications where numeric data must be encoded efficiently.
// Prompt: Generate an Interleaved2of5 barcode from the ASCII digit bytes of "12345678" and save it as PNG.
// Tags: interleaved2of5, barcode, generation, png, aspose.barcode, encode, ascii

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Interleaved 2 of 5 barcode from ASCII digit bytes
/// and saves the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        try
        {
            // Determine the full path for the output PNG file in the current directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "interleaved2of5.png");

            // Initialize the barcode generator for the Interleaved 2 of 5 symbology.
            // The second argument (code text) is left empty because we will set it using a byte array.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Interleaved2of5, string.Empty))
            {
                // Convert the numeric string "12345678" to its ASCII byte representation.
                byte[] asciiBytes = Encoding.ASCII.GetBytes("12345678");

                // Assign the ASCII bytes as the code text for the barcode.
                generator.SetCodeText(asciiBytes);

                // Save the generated barcode image to the specified path in PNG format.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or file saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}