// Title: Generate Aztec Barcode with UTF-8 Encoding and Save as JPEG
// Description: This example creates an Aztec barcode containing UTF-8 encoded text and saves the image as a JPEG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Aztec symbology using the BarcodeGenerator class. Shows how to configure ECI mode for UTF-8 encoding and export the result in JPEG format. Useful for developers needing to embed multilingual data in Aztec barcodes for mobile or document scanning applications.
// Prompt: Create an Aztec barcode with UTF-8 encoding and save as JPEG.
// Tags: aztec, barcode, utf-8, jpeg, generation, aspose.barcode, ecimode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating an Aztec barcode with UTF-8 encoding and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the JPEG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Aztec_UTF8.jpg");

        // Text to encode; includes Cyrillic characters to illustrate UTF-8 handling.
        string codeText = "Sample UTF-8 text: Привет";

        // Initialize the barcode generator for Aztec symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, codeText))
        {
            // Configure the generator to use ECI mode with UTF-8 encoding.
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.ECI;
            generator.Parameters.Barcode.Aztec.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a JPEG image.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}