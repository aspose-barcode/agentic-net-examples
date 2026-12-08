// Title: Decode Mailmark Type C Barcode and Save Format to Text File
// Description: Loads a PNG image containing a Mailmark Type C barcode, decodes it using Aspose.BarCode's Mailmark decoder, extracts the Format value, and writes the result to a text file.
// Category-Description: This example demonstrates barcode recognition and complex barcode parsing with Aspose.BarCode for .NET. It focuses on the Mailmark symbology, using BarCodeReader with DecodeType.Mailmark and ComplexCodetextReader to interpret the codetext. Developers working with postal barcodes, mail processing automation, or any scenario requiring extraction of detailed Mailmark information will find this pattern useful.
// Prompt: Load PNG Type C barcode XDimension 4, decode via BarCodeReader DecodeType.Mailmark, parse with ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, decoding, complexcodetext, format, file-output, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to read a Mailmark Type C barcode from an image,
/// decode its complex codetext, extract the Format property, and save it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode loading, decoding, and file output.
    /// </summary>
    static void Main()
    {
        // Path to the input PNG image containing the Mailmark Type C barcode.
        string imagePath = "MailmarkTypeC.png";

        // Path to the output text file where the extracted Format value will be written.
        string outputPath = "MailmarkFormat.txt";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the BarCodeReader for Mailmark decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Read all detected Mailmark barcodes from the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected.
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Use the first detected barcode result (assumed to be the target).
            string codeText = results[0].CodeText;

            // Parse the complex Mailmark codetext to obtain structured data.
            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to decode Mailmark codetext.");
                return;
            }

            // Extract the Format property as a string.
            string formatValue = mailmark.Format.ToString();

            // Write the extracted Format value to the specified text file.
            try
            {
                File.WriteAllText(outputPath, formatValue);
                Console.WriteLine($"Format value written to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }
        }
    }
}