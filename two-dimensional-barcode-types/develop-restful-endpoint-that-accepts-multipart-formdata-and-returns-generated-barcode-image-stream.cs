// Title: Generate Barcode Image Stream from Symbology Name
// Description: Demonstrates how to resolve a barcode symbology, generate a PNG image stream, and optionally verify the barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases key API classes such as BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and BarCodeReader. Typical use cases include creating barcode images for RESTful services, validating generated barcodes, and handling image streams without persisting to disk. Developers often need to map string symbology names to encode types, configure barcode parameters, and work with memory streams for efficient I/O.
// Prompt: Develop a RESTful endpoint that accepts multipart/form-data and returns generated barcode image stream.
// Tags: barcode, code128, generation, png, aspnet, aspose.barcode, stream

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Provides a console demonstration of generating a barcode image stream based on a symbology name
/// and verifying the generated barcode using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demonstration. Simulates input that would be received from a multipart/form-data request,
    /// generates a barcode image stream, saves it to a file, and verifies the barcode content.
    /// </summary>
    static void Main()
    {
        // Simulated input values that a REST endpoint might receive
        string symbologyName = "Code128";
        string codeText = "Sample123";

        // Resolve the string symbology name to the corresponding BaseEncodeType enum value
        BaseEncodeType encodeType = ResolveEncodeType(symbologyName);
        if (encodeType == null)
        {
            Console.WriteLine($"Unsupported symbology: {symbologyName}");
            return;
        }

        // Generate the barcode image and obtain it as a memory stream
        MemoryStream barcodeStream = GenerateBarcodeStream(encodeType, codeText);
        if (barcodeStream == null)
        {
            Console.WriteLine("Failed to generate barcode.");
            return;
        }

        // Persist the stream to a PNG file for demonstration purposes
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");
        using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            barcodeStream.Position = 0;
            barcodeStream.CopyTo(file);
        }

        Console.WriteLine($"Barcode image saved to: {outputPath}");

        // Verify the generated barcode by reading it back from the memory stream
        VerifyBarcode(barcodeStream);
    }

    /// <summary>
    /// Uses reflection to map a symbology name (e.g., "Code128") to the corresponding BaseEncodeType value.
    /// Returns null if the symbology is not supported.
    /// </summary>
    /// <param name="symbologyName">The name of the barcode symbology.</param>
    /// <returns>The matching BaseEncodeType or null.</returns>
    static BaseEncodeType ResolveEncodeType(string symbologyName)
    {
        // Look for a public static field on EncodeTypes that matches the provided name
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static);
        if (field == null)
        {
            return null;
        }

        // Cast the field value to BaseEncodeType
        return (BaseEncodeType)field.GetValue(null);
    }

    /// <summary>
    /// Generates a barcode image using the specified encode type and text, returning the image as a PNG memory stream.
    /// </summary>
    /// <param name="encodeType">The barcode symbology to use.</param>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <returns>A MemoryStream containing the PNG image, or null if generation fails.</returns>
    static MemoryStream GenerateBarcodeStream(BaseEncodeType encodeType, string codeText)
    {
        MemoryStream ms = new MemoryStream();
        try
        {
            // Initialize the generator with the chosen symbology and text
            using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Example of configuring a simple barcode parameter
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Save the generated barcode as PNG into the memory stream
                generator.Save(ms, BarCodeImageFormat.Png);
            }

            // Reset stream position for subsequent reading
            ms.Position = 0;
            return ms;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
            ms.Dispose();
            return null;
        }
    }

    /// <summary>
    /// Reads the barcode from the provided memory stream and writes decoded information to the console.
    /// </summary>
    /// <param name="barcodeStream">The memory stream containing the barcode image.</param>
    static void VerifyBarcode(MemoryStream barcodeStream)
    {
        try
        {
            // Initialize a reader for the specific barcode type (Code128 in this example)
            using (BarCodeReader reader = new BarCodeReader(barcodeStream, DecodeType.Code128))
            {
                // Iterate through all detected barcodes (typically one)
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                    Console.WriteLine($"Decoded CodeType: {result.CodeType}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading barcode: {ex.Message}");
        }
    }
}