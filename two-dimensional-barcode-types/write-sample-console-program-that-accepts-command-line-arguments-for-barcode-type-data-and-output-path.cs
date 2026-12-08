// Title: Generate Barcode from Command-Line Arguments
// Description: This example shows how to create a barcode image using Aspose.BarCode by providing the barcode symbology, data string, and output file path through command‑line arguments.
// Category-Description: Aspose.BarCode generation examples illustrate using the BarcodeGenerator class together with EncodeTypes to produce various barcode symbologies. Typical scenarios include creating product labels, QR codes, or inventory tags programmatically. Developers often need to accept runtime parameters for symbology selection, data content, and output format, making this pattern useful for console utilities and CI pipelines.
// Prompt: Write a sample console program that accepts command‑line arguments for barcode type, data, and output path.
// Tags: barcode, symbology, generation, png, aspose.barcode, console, command-line

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Console application that generates a barcode image based on command‑line parameters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses arguments for symbology, data, and output path, then creates and saves the barcode.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] symbology name, [1] data text, [2] output file path.</param>
    static void Main(string[] args)
    {
        // Default values used when arguments are not supplied
        string symbologyName = "Code128";
        string codeText = "12345678";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Override defaults with provided arguments, if any
        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
            symbologyName = args[0];
        if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1]))
            codeText = args[1];
        if (args.Length > 2 && !string.IsNullOrWhiteSpace(args[2]))
            outputPath = args[2];

        // Resolve the symbology name to a BaseEncodeType enum value using reflection
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
        if (field == null)
        {
            Console.WriteLine($"Unknown barcode symbology: {symbologyName}");
            return;
        }

        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
        if (encodeType == null)
        {
            Console.WriteLine($"Failed to obtain encode type for symbology: {symbologyName}");
            return;
        }

        // Ensure the output directory exists before saving the image
        string directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Generate the barcode and save it to the specified path
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
        {
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode generated: {outputPath}");
    }
}