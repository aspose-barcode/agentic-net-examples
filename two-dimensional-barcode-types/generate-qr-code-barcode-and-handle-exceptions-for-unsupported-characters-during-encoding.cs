// Title: Generate QR Code and Handle Unsupported Characters Exception
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, setting binary encode mode, and catching exceptions when the input contains characters not supported by that mode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR Code creation and error handling. It showcases the use of BarcodeGenerator, EncodeTypes, and QREncodeMode to configure barcode parameters, a common task for developers needing to produce QR codes programmatically while ensuring input validity. Typical use cases include generating QR codes for URLs, product information, or authentication data where input validation is critical.
/// Prompt: Generate a QR Code barcode and handle exceptions for unsupported characters during encoding.
// Tags: qr code, barcode generation, exception handling, binary mode, unsupported characters, aspose.barcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR Code barcode and demonstrates handling of unsupported characters during encoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR Code, forces binary encoding, and catches any exceptions caused by unsupported characters.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_generated.png");

        // Sample text containing Unicode characters that are not supported in Binary mode
        string codeText = "テスト"; // Japanese Katakana characters

        try
        {
            // Initialize the barcode generator for QR code with the provided text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
            {
                // Configure the generator to throw an exception if the code text is invalid for the selected settings
                generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;

                // Set the QR code encode mode to Binary, which does not support Unicode characters
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Binary;

                // Generate the QR code image and save it as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);

                // Inform the user of successful generation
                Console.WriteLine($"QR Code generated successfully at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output the exception message when unsupported characters cause an error
            Console.WriteLine($"Exception during QR Code generation: {ex.Message}");
        }
    }
}