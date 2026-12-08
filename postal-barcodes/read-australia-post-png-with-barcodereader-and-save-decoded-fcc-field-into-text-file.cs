// Title: Read Australia Post barcode PNG and extract FCC field
// Description: Demonstrates generating an Australia Post barcode, reading it with BarCodeReader, extracting the first two characters (the FCC field), and saving that value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes and BarCodeReader to decode them, focusing on the Australia Post symbology. Developers working with postal services often need to encode customer information, read it back, and process specific fields such as the FCC. The key API classes demonstrated are BarcodeGenerator, BarCodeReader, and related parameter objects, which are commonly used for creating, scanning, and extracting data from barcodes in .NET applications.
// Prompt: Read an Australia Post PNG with BarCodeReader and save the decoded FCC field into a text file.
// Tags: australia post, barcode, read, write, fcc, png, aspose.barcode, generation, recognition, text file

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates an Australia Post barcode, reads it,
/// extracts the FCC field, and writes the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define file paths for the generated image and the output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPost.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPost_FCC.txt");

        // ------------------------------------------------------------
        // Generate a sample Australia Post barcode and save it as PNG.
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567ASPOSE"))
        {
            // Set visual parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Use the CTable encoding for customer information.
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the barcode image.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode image and extract the FCC field (first two characters).
        // ------------------------------------------------------------
        string fcc = string.Empty;
        using (var reader = new BarCodeReader(imagePath, DecodeType.AustraliaPost))
        {
            // Ensure the reader interprets customer information using the same CTable.
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Process the first detected barcode result.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                if (!string.IsNullOrEmpty(result.CodeText) && result.CodeText.Length >= 2)
                {
                    // Extract the FCC field (first two characters of the decoded text).
                    fcc = result.CodeText.Substring(0, 2);
                }
                break; // Only the first result is needed.
            }
        }

        // ------------------------------------------------------------
        // Write the extracted FCC field to a text file.
        // ------------------------------------------------------------
        try
        {
            File.WriteAllText(outputPath, fcc);
            Console.WriteLine($"FCC field saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing FCC to file: {ex.Message}");
        }
    }
}