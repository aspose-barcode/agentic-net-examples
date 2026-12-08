// Title: Dynamic Australia Post Barcode Interpreting Type Selection
// Description: Demonstrates how to generate and read an Australia Post barcode while switching the CustomerInformationInterpretingType at runtime based on a command‑line argument.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on postal symbologies. It showcases key API classes such as BarcodeGenerator, BarCodeReader, and AustraliaPostSettings. Typical use cases include creating and decoding Australia Post barcodes for mailing applications, where developers often need to adjust encoding tables (CTable, NTable, Other) dynamically based on business rules or user input. The snippet serves as a reference for developers searching for runtime configuration of postal barcode settings.
// Prompt: Write code that switches AustraliaPostSettings.CustomerInformationInterpretingType at runtime based on user selection.
// Tags: australia post, barcode, customerinformationinterpretingtype, generation, recognition, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates runtime selection of CustomerInformationInterpretingType for Australia Post barcodes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses a command‑line argument to choose the interpreting type, generates a barcode,
    /// reads it back, and displays results.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument specifies the interpreting type (CTable, NTable, or Other).</param>
    static void Main(string[] args)
    {
        // Determine interpreting type from command‑line or default to CTable
        string typeArg = args.Length > 0 ? args[0] : "CTable";
        CustomerInformationInterpretingType interpretingType;
        switch (typeArg.Trim().ToUpperInvariant())
        {
            case "CTABLE":
                interpretingType = CustomerInformationInterpretingType.CTable;
                break;
            case "NTABLE":
                interpretingType = CustomerInformationInterpretingType.NTable;
                break;
            case "OTHER":
                interpretingType = CustomerInformationInterpretingType.Other;
                break;
            default:
                Console.WriteLine($"Unknown type '{typeArg}'. Use CTable, NTable, or Other.");
                return;
        }

        // Prepare a temporary output folder for the generated barcode image
        string outDir = Path.Combine(Path.GetTempPath(), "AustraliaPostDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outDir);
        string barcodePath = Path.Combine(outDir, "AustraliaPost.png");

        // Sample code text without customer information (valid for all interpreting types)
        string codeText = "6201234567";

        // Generate the Australia Post barcode using the selected interpreting type
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = interpretingType;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the generated barcode and apply the same interpreting type for decoding
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = interpretingType;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"InterpretingType: {interpretingType}");
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }

        // Optional cleanup (commented out to allow inspection of generated files)
        // File.Delete(barcodePath);
        // Directory.Delete(outDir);
    }
}