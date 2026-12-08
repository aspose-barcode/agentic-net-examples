// Title: Command‑Line Barcode Generation Utility
// Description: Generates a barcode image using Aspose.BarCode based on user‑provided symbology, data, and output file path.
// Category-Description: This example demonstrates the Aspose.BarCode generation API, showing how to map a symbology name to a BaseEncodeType via reflection, configure barcode parameters, and save the result in PNG format. It belongs to the barcode creation category, where developers commonly need to produce images for inventory, shipping, or ticketing systems using classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Create a custom barcode generation utility that accepts command‑line arguments for symbology, data, and output path.
// Tags: barcode, symbology, generation, command-line, png, aspose.barcode, encode-types, barcodegenerator

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple command‑line utility to generate barcodes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses command‑line arguments for symbology, data, and output path,
    /// then creates and saves a barcode image.
    /// </summary>
    /// <param name="args">
    /// Expected arguments:
    /// 0 – Symbology name (e.g., "Code128")
    /// 1 – Data to encode
    /// 2 – Output file path (including file name and extension)
    /// </param>
    static void Main(string[] args)
    {
        // Default values used when arguments are missing
        string symbologyName = "Code128";
        string data = "123456";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Override defaults with supplied arguments, if any
        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
            symbologyName = args[0];
        if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1]))
            data = args[1];
        if (args.Length > 2 && !string.IsNullOrWhiteSpace(args[2]))
            outputPath = args[2];

        // Resolve the symbology name to a BaseEncodeType enum value using reflection
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {symbologyName}");
            return;
        }

        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
        if (encodeType == null)
        {
            Console.WriteLine($"Failed to obtain encode type for symbology: {symbologyName}");
            return;
        }

        // Ensure the directory for the output file exists
        string? dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        try
        {
            // Create the barcode generator with the resolved type and data
            using (var generator = new BarcodeGenerator(encodeType, data))
            {
                // Optional: increase X dimension for better visibility
                generator.Parameters.Barcode.XDimension.Pixels = 3f;

                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode generated: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}