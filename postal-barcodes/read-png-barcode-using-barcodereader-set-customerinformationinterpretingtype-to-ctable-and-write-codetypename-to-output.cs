// Title: Read PNG barcode with BarCodeReader and output CodeTypeName
// Description: Demonstrates reading a PNG image containing an Australia Post barcode, configuring the reader to interpret customer information using the CTable encoding, and writing the detected barcode symbology name to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator to create a barcode, BarCodeReader to decode it, and the CustomerInformationInterpretingType property to control how Australia Post customer data is interpreted. Developers working with postal services, logistics, or any scenario requiring barcode creation and reading will find these APIs essential for handling encoding tables, image formats, and result extraction.
// Prompt: Read PNG barcode using BarCodeReader, set CustomerInformationInterpretingType to CTable, and write CodeTypeName to output file.
// Tags: barcode, png, read, ctable, australiapost, codetypename, output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that generates an Australia Post barcode, reads it from a PNG file,
/// configures the reader to use CTable interpretation, and writes the detected CodeTypeName to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AustraliaPostSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated barcode image and the result text file
        string imagePath = Path.Combine(tempFolder, "barcode.png");
        string outputPath = Path.Combine(tempFolder, "result.txt");

        // ------------------------------------------------------------
        // Generate a sample Australia Post barcode with CTable encoding
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567ASPOSE"))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Configure the encoding table to CTable (customer information interpreting type)
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read the barcode from the PNG image and set interpreting type
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.AustraliaPost))
        {
            // Ensure the reader interprets customer information using CTable
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Iterate through detected barcodes (expecting only one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Write the detected CodeTypeName to the output text file
                File.WriteAllText(outputPath, result.CodeTypeName);
                // Stop after the first barcode is processed
                break;
            }
        }

        // Output the location of the result file for verification
        Console.WriteLine("CodeTypeName written to: " + outputPath);
    }
}