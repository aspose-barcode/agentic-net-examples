// Title: Read Australia Post CTable barcode and save cleaned CodeText
// Description: This example generates an Australia Post barcode using CTable encoding, reads it back with the IgnoreEndingFillingPatternsForCTable option enabled, and writes the cleaned CodeText to a text file.
// Category-Description: Demonstrates core Aspose.BarCode operations such as barcode generation (BarcodeGenerator) and barcode recognition (BarCodeReader) for Australia Post symbology. Typical scenarios include creating shipping labels, scanning postal barcodes, and extracting customer information while handling CTable specific decoding nuances. Developers often need to configure decoding settings like IgnoreEndingFillingPatternsForCTable to obtain accurate, cleaned data.
// Prompt: Read a PNG Australia Post barcode with CTable decoding, enable IgnoreEndingFillingPatternsForCTable, and save cleaned CodeText.
// Tags: australia post, ctable, barcode generation, barcode reading, png, codetext, ignoreendingfillingpatterns, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates an Australia Post barcode with CTable encoding,
/// reads it back while ignoring ending filling patterns, and saves the cleaned CodeText.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, reading, and saving of barcode data.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated barcode image and the output text file
        string barcodePath = Path.Combine(tempFolder, "AustraliaPostCTable.png");
        string cleanedTextPath = Path.Combine(tempFolder, "CleanedCodeText.txt");

        // ------------------------------------------------------------
        // Generate a sample Australia Post barcode with CTable encoding
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567ASPOSE"))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Use CTable encoding for the Australian Post barcode
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the barcode as a PNG image
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode with CTable decoding and ignore ending filling patterns
        // ------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Configure the reader to interpret customer information using CTable
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Enable ignoring of ending filling patterns for CTable decoding
            reader.BarcodeSettings.AustraliaPost.IgnoreEndingFillingPatternsForCTable = true;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            // Extract the cleaned CodeText from the first detected result
            string cleanedCodeText = results[0].CodeText ?? string.Empty;

            // Save the cleaned CodeText to a text file
            File.WriteAllText(cleanedTextPath, cleanedCodeText);

            // Output the location and content of the cleaned CodeText
            Console.WriteLine("Cleaned CodeText saved to: " + cleanedTextPath);
            Console.WriteLine("CodeText: " + cleanedCodeText);
        }
    }
}