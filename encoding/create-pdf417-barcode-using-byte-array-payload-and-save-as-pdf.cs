// Title: Generate PDF417 Barcode from Byte Array and Save as PDF
// Description: Demonstrates creating a PDF417 barcode using a raw byte array as the payload and saving the result to a PDF file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Pdf417 to encode binary data. Typical use cases include embedding binary information (e.g., file fragments, encrypted data) into a PDF417 symbol and exporting it to common document formats such as PDF. Developers working with barcode creation often need to adjust visual parameters like XDimension and choose appropriate output formats.
// Prompt: Create a PDF417 barcode using byte array payload and save as PDF.
// Tags: pdf417, barcode, generation, pdf, byte-array, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode from a byte array and saves it as a PDF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define a sample byte array payload to encode
        byte[] payload = new byte[] { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Determine the output PDF file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417Barcode.pdf");

        try
        {
            // Initialize the barcode generator for PDF417 symbology
            using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417))
            {
                // Assign the byte array as the code text (binary payload)
                generator.SetCodeText(payload);

                // Optional: adjust the module (X) size for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Save the generated barcode directly to a PDF file
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
            }

            // Inform the user that the PDF was created successfully
            Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}