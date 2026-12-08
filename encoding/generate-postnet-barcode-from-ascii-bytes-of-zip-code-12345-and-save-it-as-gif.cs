// Title: Generate Postnet barcode from ZIP code and save as GIF
// Description: Demonstrates creating a Postnet barcode from the ASCII representation of a US ZIP code and saving the image as a GIF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Postnet. Typical use cases include encoding postal codes for mailing automation, printing, or digital storage. Developers often need to convert text to barcode images in various formats, set code text from byte arrays, and save the result to a file.
// Prompt: Generate a Postnet barcode from the ASCII bytes of the ZIP code "12345" and save it as GIF.
// Tags: postnet, barcode, generation, gif, ascii, aspose.barcode, encode types

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Postnet barcode from a ZIP code and saves it as a GIF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the ZIP code to encode.
        string zip = "12345";

        // Convert the ZIP code string to its ASCII byte representation.
        byte[] zipBytes = Encoding.ASCII.GetBytes(zip);

        // Build the full path for the output GIF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Postnet.gif");

        // Initialize the barcode generator for the Postnet symbology with an empty initial code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, ""))
        {
            // Set the code text using the ASCII byte array.
            generator.SetCodeText(zipBytes);

            // Save the generated barcode image as a GIF file.
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Postnet barcode saved to: {outputPath}");
    }
}