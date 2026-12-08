// Title: Decode Australia Post barcode from PNG and write code text to file
// Description: Demonstrates configuring BarCodeReader for Australia Post N-Table decoding, reading a PNG image, and persisting the extracted CodeText.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with specific DecodeType and barcode settings such as CustomerInformationInterpretingType. Typical use cases include processing Australia Post mail items, extracting address data, and integrating barcode data into downstream systems. Developers often need to customize decoding options and write results to files or databases.
// Prompt: Configure BarCodeReader to use DecodeType.AustraliaPost, set CustomerInformationInterpretingType to NTable, and decode PNG image. Read a supplied Australia Post PNG and save CodeText to a local text file.
// Tags: australia post, barcode decoding, png, codetext output, aspose.barcode, barcodereader, customerinformationinterpretingtype

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads an Australia Post barcode from a PNG file,
/// extracts the CodeText, and saves it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build full paths for the input image and the output text file.
        string imageFile = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPostNTable.png");
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPostCodeText.txt");

        // Verify that the PNG image exists before attempting to read it.
        if (!File.Exists(imageFile))
        {
            Console.WriteLine($"Image file not found: {imageFile}");
            return;
        }

        // Initialize BarCodeReader for Australia Post decoding.
        using (BarCodeReader reader = new BarCodeReader(imageFile, DecodeType.AustraliaPost))
        {
            // Configure the reader to interpret customer information using the N‑Table format.
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;

            string codeText = null;

            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                codeText = result.CodeText;
            }

            // If a barcode was found, write its CodeText to the output file.
            if (codeText != null)
            {
                try
                {
                    File.WriteAllText(outputFile, codeText);
                    Console.WriteLine($"CodeText saved to: {outputFile}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to write output file: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}