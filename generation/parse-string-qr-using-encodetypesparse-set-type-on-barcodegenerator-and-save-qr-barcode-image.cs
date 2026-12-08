// Title: Generate QR Code Barcode Using Parsed Encode Type
// Description: Demonstrates parsing a symbology name string to an EncodeTypes value, configuring a BarcodeGenerator, and saving the QR code as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use EncodeTypes, BarcodeGenerator, and BarCodeImageFormat to create barcode images. Typical use cases include generating QR codes for URLs, product information, or authentication data. Developers often need to dynamically select symbologies at runtime, configure generator settings, and export images in common formats.
// Prompt: Parse the string "QR" using EncodeTypes.Parse, set the type on BarcodeGenerator, and save the QR barcode image.
// Tags: qr, barcode, generation, png, aspose.barcode, encode-types, symbology

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that parses a barcode symbology name, creates a QR code, and saves it as an image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses "QR" to a BaseEncodeType, generates a QR code, and writes it to a PNG file.
    /// </summary>
    static void Main()
    {
        // The symbology name we want to generate (QR code)
        string symbologyName = "QR";

        // Resolve the symbology name to a BaseEncodeType using reflection on EncodeTypes
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {symbologyName}");
            return;
        }

        // Retrieve the actual encode type instance
        BaseEncodeType encodeType = field.GetValue(null) as BaseEncodeType;
        if (encodeType == null)
        {
            Console.WriteLine($"Failed to obtain encode type for: {symbologyName}");
            return;
        }

        // Determine the output file path (qr.png in the current directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr.png");

        // Create and configure the barcode generator with the parsed type and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, "Sample QR Code"))
        {
            // Ensure the generator's BarcodeType matches the parsed encode type
            generator.BarcodeType = encodeType;

            // Save the generated QR barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"QR barcode saved to: {outputPath}");
    }
}