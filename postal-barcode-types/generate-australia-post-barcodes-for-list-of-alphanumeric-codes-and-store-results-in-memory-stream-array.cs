// Title: Generate Australia Post barcodes and store in memory streams
// Description: Demonstrates creating Australia Post barcodes from a list of alphanumeric codes and saving each image as a PNG in a MemoryStream.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.AustraliaPost. It shows setting visual parameters, selecting the appropriate encoding table for customer information, and exporting the result to in‑memory PNG images. Developers working with postal symbologies often need to generate barcodes programmatically for batch processing or integration with document workflows.
// Prompt: Generate Australia Post barcodes for a list of alphanumeric codes and store results in a memory stream array.
// Tags: australia post, barcode generation, png, aspose.barcode, generation, memorystream

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates Australia Post barcodes from a set of codes
/// and stores each PNG image in a <see cref="MemoryStream"/> collection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates barcodes, writes diagnostic information, and cleans up resources.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define sample Australia Post codes (FCC + DPID + optional customer info)
        var codes = new List<string>
        {
            "1100000000",               // FCC 11, no customer info
            "5901234567AB",             // FCC 59, 2 CTable chars
            "6201234567ASPO",           // FCC 62, 5 CTable chars
            "6201234567",               // FCC 62, no customer info
            "5901234567XYZ12"           // FCC 59, 5 CTable chars (max)
        };

        // Collection that will hold the generated barcode images in memory
        var barcodeStreams = new List<MemoryStream>();

        // Iterate over each code and generate the corresponding barcode
        foreach (var code in codes)
        {
            // Create a generator for the Australia Post symbology
            using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, code))
            {
                // Configure visual appearance
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 50;

                // Use CTable encoding when customer information is present
                generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

                // Save the barcode image to a memory stream in PNG format
                var ms = new MemoryStream();
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset position for downstream consumers
                barcodeStreams.Add(ms);
            }
        }

        // Output diagnostic information about the generated barcodes
        Console.WriteLine($"Generated {barcodeStreams.Count} Australia Post barcode images in memory.");
        for (int i = 0; i < barcodeStreams.Count; i++)
        {
            Console.WriteLine($"Barcode {i + 1}: Size = {barcodeStreams[i].Length} bytes");
        }

        // Release all memory streams
        foreach (var ms in barcodeStreams)
        {
            ms.Dispose();
        }
    }
}