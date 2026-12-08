// Title: Generate Australian Post barcode using NTable encoding and save as PNG
// Description: Demonstrates how to configure Aspose.BarCode to generate an Australian Post barcode with the NTable encoding table and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on postal symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create and customize barcodes, a common requirement for shipping, logistics, and mailing applications where developers need precise control over barcode parameters such as dimensions and encoding tables.
// Prompt: Set BarcodeGenerator.Parameters.Barcode.AustralianPost.EncodingTable to CustomerInformationInterpretingType.NTable, then generate and save PNG barcode. Use a valid FCC/sorting-code/customer-information payload for that table.
// Tags: australianpost, barcode, generation, png, encodingtable, aspose.barcode, customerinformationinterpretingtype

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Australian Post barcode using the NTable encoding
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output folder and ensure it exists
        string outputFolder = Path.Combine(Environment.CurrentDirectory, "output");
        Directory.CreateDirectory(outputFolder);

        // Full path for the generated PNG image
        string outputPath = Path.Combine(outputFolder, "AustraliaPost_NTable.png");

        // Payload: FCC 59, 8‑digit sorting code, numeric customer information
        string codeText = "590123456701234";

        // Create a barcode generator for the Australian Post symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set visual parameters: module size and bar height
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Configure the encoding table to NTable (customer information interpreting type)
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}