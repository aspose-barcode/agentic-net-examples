// Title: Generate Australian Post barcode with custom encoding table and save as PNG
// Description: Demonstrates setting the AustralianPost encoding table to 'Other' and generating a PNG barcode using a valid FCC/sorting-code/customer-information payload.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode for .NET. It shows how to configure barcode parameters such as XDimension, BarHeight, and specific symbology options like AustralianPost encoding tables. Developers often need to generate postal barcodes with custom payloads for mailing and logistics applications.
// Prompt: Set BarcodeGenerator.Parameters.Barcode.AustralianPost.EncodingTable to CustomerInformationInterpretingType.Other, then generate and save PNG barcode. Use a valid FCC/sorting-code/customer-information payload for that table.
// Tags: australianpost, barcode, generation, png, encodingtable, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Australian Post barcode using the 'Other' encoding table
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outPath = Path.Combine(outputDir, "AustraliaPostOther.png");

        // FCC 62, 8‑digit sorting code, customer info using symbols 0‑3 (Other table)
        string codeText = "62012345670123";

        // Initialize the barcode generator with AustralianPost symbology and the payload
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set visual parameters
            gen.Parameters.Barcode.XDimension.Pixels = 4;
            gen.Parameters.Barcode.BarHeight.Pixels = 50;

            // Configure the encoding table to 'Other' for custom customer information
            gen.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.Other;

            // Save the barcode as a PNG image
            gen.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outPath}");
    }
}