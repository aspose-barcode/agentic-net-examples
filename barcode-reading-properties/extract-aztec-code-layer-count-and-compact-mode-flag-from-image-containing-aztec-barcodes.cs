// Title: Extract Aztec barcode layer count and compact mode flag
// Description: Demonstrates how to generate compact and full‑range Aztec barcodes, then read them back to obtain the layers count and whether the barcode is in compact mode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows usage of BarcodeGenerator for creating Aztec symbols and BarCodeReader for decoding them, including accessing extended Aztec properties via reflection. Developers working with Aztec symbology often need to retrieve metadata such as layer count or symbol mode after scanning a barcode.
// Prompt: Extract Aztec Code layer count and compact mode flag from an image containing Aztec barcodes.
// Tags: aztec,barcode,layers,compactmode,generation,recognition,reflection,aspose.barcode

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Generates sample Aztec barcodes (compact and full‑range) and extracts
/// their layer count and compact‑mode flag using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images,
    /// reads them, and prints extracted Aztec metadata to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "AztecDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the two barcode images
        string compactPath = Path.Combine(tempFolder, "AztecCompact.png");
        string fullRangePath = Path.Combine(tempFolder, "AztecFullRange.png");

        // Generate a compact Aztec barcode (max 3 layers)
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Aztec, "CompactDemo"))
        {
            gen.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Compact;
            gen.Parameters.Barcode.Aztec.LayersCount = 3;
            gen.Save(compactPath, BarCodeImageFormat.Png);
        }

        // Generate a full‑range Aztec barcode (10 layers)
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Aztec, "FullRangeDemo"))
        {
            gen.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;
            gen.Parameters.Barcode.Aztec.LayersCount = 10;
            gen.Save(fullRangePath, BarCodeImageFormat.Png);
        }

        // Process each generated image and extract Aztec metadata
        string[] files = new[] { compactPath, fullRangePath };
        foreach (string file in files)
        {
            Console.WriteLine($"Processing file: {Path.GetFileName(file)}");

            if (!File.Exists(file))
            {
                Console.WriteLine("File not found.");
                continue;
            }

            // Initialize a reader for Aztec barcodes
            using (BarCodeReader reader = new BarCodeReader(file, DecodeType.Aztec))
            {
                // Iterate through all detected barcodes in the image
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");

                    // Access extended Aztec information via reflection
                    object aztecExt = result.Extended?.Aztec;
                    if (aztecExt != null)
                    {
                        // Retrieve LayersCount property
                        int layersCount = GetIntProperty(aztecExt, "LayersCount");
                        Console.WriteLine($"LayersCount: {(layersCount >= 0 ? layersCount.ToString() : "not available")}");

                        // Retrieve SymbolMode property and determine compact flag
                        object symbolModeObj = GetProperty(aztecExt, "SymbolMode");
                        if (symbolModeObj != null && symbolModeObj.GetType() == typeof(AztecSymbolMode))
                        {
                            AztecSymbolMode mode = (AztecSymbolMode)symbolModeObj;
                            bool isCompact = mode == AztecSymbolMode.Compact;
                            Console.WriteLine($"IsCompactMode: {isCompact}");
                        }
                        else
                        {
                            Console.WriteLine("IsCompactMode: not available");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Extended Aztec data not available.");
                    }
                }
            }

            Console.WriteLine();
        }

        // Optional cleanup of temporary files
        // Directory.Delete(tempFolder, true);
    }

    /// <summary>
    /// Returns the integer value of a property or -1 if the property is missing or not an int.
    /// </summary>
    static int GetIntProperty(object obj, string propertyName)
    {
        PropertyInfo prop = obj.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (prop != null && prop.PropertyType == typeof(int))
        {
            return (int)prop.GetValue(obj);
        }
        return -1;
    }

    /// <summary>
    /// Returns the value of a property or null if the property is missing.
    /// </summary>
    static object GetProperty(object obj, string propertyName)
    {
        PropertyInfo prop = obj.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        return prop?.GetValue(obj);
    }
}