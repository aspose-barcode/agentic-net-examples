// Title: Generate PNG Barcodes for Multiple Symbologies Using Aspose.BarCode
// Description: Demonstrates how to create separate PNG barcode images for a set of symbologies by mapping each symbology to a valid payload and using Aspose.BarCode's EncodeTypes.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode. It showcases the use of EncodeTypes, BarcodeGenerator, and image export APIs to produce barcode images. Developers often need to generate barcodes for different symbologies in batch, customize common parameters, and save them in standard image formats such as PNG.
// Prompt: Generate separate PNG barcode images for selected documented EncodeTypes using a supplied per-symbology map of valid payloads.
// Tags: barcode, symbology, generation, png, aspose.barcode, encodetypes, csharp

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates PNG barcode images for a predefined set of symbologies using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates an output folder, iterates over a symbology‑payload map,
    /// and generates a PNG file for each barcode.
    /// </summary>
    static void Main()
    {
        // Map of symbology names to valid payloads
        var symbologyPayloads = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Code128", "ABC123" },
            { "QR", "https://example.com" },
            { "DataMatrix", "DM12345" },
            { "Aztec", "AztecPayload" },
            { "Pdf417", "PDF417Sample" }
        };

        // Create a unique temporary folder for the generated images
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Generate a barcode image for each entry in the map
        foreach (var kvp in symbologyPayloads)
        {
            string symbologyName = kvp.Key;
            string payload = kvp.Value;
            string filePath = Path.Combine(outputFolder, $"{symbologyName}.png");

            GenerateBarcode(symbologyName, payload, filePath);
        }

        Console.WriteLine($"Barcodes generated in: {outputFolder}");
    }

    /// <summary>
    /// Resolves the symbology name to an <see cref="EncodeTypes"/> field, creates a <see cref="BarcodeGenerator"/>,
    /// applies common settings, and saves the barcode as a PNG file.
    /// </summary>
    /// <param name="symbologyName">The name of the symbology (e.g., "Code128").</param>
    /// <param name="payload">The data to encode in the barcode.</param>
    /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
    static void GenerateBarcode(string symbologyName, string payload, string outputPath)
    {
        // Resolve symbology name to EncodeTypes field via reflection
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {symbologyName}");
            return;
        }

        // Retrieve the EncodeTypes instance
        BaseEncodeType encodeType = field.GetValue(null) as BaseEncodeType;
        if (encodeType == null)
        {
            Console.WriteLine($"Failed to obtain encode type for: {symbologyName}");
            return;
        }

        try
        {
            // Initialize the generator with the resolved type and payload
            using (var generator = new BarcodeGenerator(encodeType, payload))
            {
                // Set a common parameter (X‑dimension) for better visual consistency
                generator.Parameters.Barcode.XDimension.Point = 2f;

                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Saved {symbologyName} barcode to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating {symbologyName}: {ex.Message}");
        }
    }
}