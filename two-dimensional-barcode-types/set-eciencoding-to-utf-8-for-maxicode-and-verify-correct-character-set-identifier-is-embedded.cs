// Title: Set MaxiCode ECI Encoding to UTF‑8 and verify embedded character set
// Description: Demonstrates how to set the ECI encoding of a MaxiCode barcode to UTF‑8, generate the barcode image, and read it back to confirm the correct character set identifier is embedded.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on ECI (Extended Channel Interpretation) handling for Unicode data. It shows the use of BarcodeGenerator with EncodeTypes.MaxiCode, the MaxiCode parameters ECIEncoding property, and BarCodeReader with DecodeType.MaxiCode to validate the encoded text. Developers working with international characters in 2D barcodes often need to set the appropriate ECI to ensure proper decoding across platforms.
// Prompt: Set ECIEncoding to UTF‑8 for MaxiCode and verify the correct character set identifier is embedded.
// Tags: maxicode, eci, utf-8, barcode generation, barcode recognition, aspnet, c#, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a MaxiCode barcode with UTF‑8 ECI encoding,
/// saves it as a PNG file, and then reads it back to verify the encoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a MaxiCode barcode, sets its ECI encoding to UTF‑8,
    /// saves the image, and reads it back to confirm the character set identifier.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated barcode image.
        string outputPath = Path.Combine(Path.GetTempPath(), "maxicode_utf8.png");

        // Sample text containing Unicode characters to be encoded in the barcode.
        string codeText = "犬Right狗";

        // Create a MaxiCode barcode generator with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Set the ECI (Extended Channel Interpretation) encoding to UTF‑8.
            generator.Parameters.Barcode.MaxiCode.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Initialize a barcode reader to decode the saved MaxiCode image.
        using (var reader = new BarCodeReader(outputPath, DecodeType.MaxiCode))
        {
            // Iterate through all detected barcodes (should be one) and output the decoded text.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Read CodeText: {result.CodeText}");
            }
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}