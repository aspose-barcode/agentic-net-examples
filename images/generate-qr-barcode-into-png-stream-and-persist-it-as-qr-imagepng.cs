// Title: Generate QR Code and Save as PNG File
// Description: This example creates a QR barcode from a text string, writes it to a memory stream in PNG format, and saves the image to disk.
// Category-Description: Demonstrates basic Aspose.BarCode generation workflow using BarcodeGenerator and BarCodeImageFormat. Typical for developers needing to produce QR codes for URLs, contact info, or product data and store them as image files. Covers memory stream handling, file I/O, and error handling in barcode creation.
// Prompt: Generate a QR barcode into a PNG stream and persist it as "qr_image.png".
// Tags: qr,barcode,generation,png,aspose.barcode,aspose.barcode.generation,stream,filestream

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides entry point for QR code generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a QR barcode, saves it as a PNG file, and handles any errors.
    /// </summary>
    static void Main()
    {
        // Output file name and the text to encode in the QR code
        const string outputFile = "qr_image.png";
        const string codeText = "Hello World";

        try
        {
            // Create a memory stream to hold the generated barcode image
            using (MemoryStream ms = new MemoryStream())
            {
                // Initialize the barcode generator for QR symbology with the desired text
                using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
                {
                    // Save the generated barcode into the memory stream in PNG format
                    generator.Save(ms, BarCodeImageFormat.Png);
                }

                // Reset stream position to the beginning before reading
                ms.Position = 0;

                // Write the memory stream contents to a file on disk
                using (FileStream file = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                {
                    ms.CopyTo(file);
                }
            }

            // Inform the user that the QR code was saved successfully
            Console.WriteLine($"QR code saved to {outputFile}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during the process
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}