// Title: Encode MaxiCode in Binary Mode and Handle Unicode Exceptions
// Description: Demonstrates generating a MaxiCode barcode in binary mode using a byte array and shows how the library throws an exception when Unicode text is supplied in binary mode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on the MaxiCode symbology. It illustrates the use of BarcodeGenerator, EncodeTypes, and MaxiCodeEncodeMode to create barcodes, a common task for developers integrating shipping or logistics solutions. Typical use cases include encoding binary payloads for automated sorting systems and handling invalid input scenarios.
// Prompt: Encode MaxiCode data in Binary mode and handle exceptions for Unicode characters.
// Tags: maxicode, binary, unicode, exception, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a demo that creates a MaxiCode barcode in binary mode and
/// demonstrates exception handling when Unicode characters are used in that mode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output folder for the generated images.
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // ---------- Binary mode with a byte array ----------
        // Define raw binary data to encode.
        byte[] binaryData = { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };
        // Path for the binary MaxiCode image.
        string binaryPath = Path.Combine(outputDir, "maxicode_binary.png");

        // Generate the barcode using the binary data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode))
        {
            // Set the code text to the binary byte array.
            generator.SetCodeText(binaryData);
            // Configure the MaxiCode encoder to binary mode.
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Binary;

            try
            {
                // Save the barcode as a PNG image.
                generator.Save(binaryPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Binary MaxiCode saved to: {binaryPath}");
            }
            catch (Exception ex)
            {
                // Handle any errors that occur during generation.
                Console.WriteLine($"Error generating binary MaxiCode: {ex.Message}");
            }
        }

        // ---------- Attempt Unicode text in Binary mode ----------
        // Unicode string that is not allowed in binary mode.
        string unicodeText = "犬Right狗";
        // Path for the Unicode attempt image.
        string unicodePath = Path.Combine(outputDir, "maxicode_unicode.png");

        // Generate the barcode using the Unicode string (expected to fail).
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, unicodeText))
        {
            // Set the encoder to binary mode, which does not support Unicode.
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Binary;

            try
            {
                // Attempt to save the barcode; this should raise an exception.
                generator.Save(unicodePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Unicode MaxiCode saved to: {unicodePath}");
            }
            catch (Exception ex)
            {
                // Expected exception handling for invalid Unicode input.
                Console.WriteLine($"Unicode not allowed in Binary mode: {ex.Message}");
            }
        }

        // Indicate that the demo has finished.
        Console.WriteLine("Demo completed.");
    }
}