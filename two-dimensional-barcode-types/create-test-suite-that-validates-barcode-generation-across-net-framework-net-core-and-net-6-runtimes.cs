// Title: Barcode Generation and Validation Test Suite
// Description: Demonstrates creating barcodes of various symbologies, saving them as PNG files, and verifying them by reading back the encoded data.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing the use of BarcodeGenerator, BarCodeReader, and related parameter classes. It illustrates typical use cases such as automated testing of barcode output across .NET Framework, .NET Core, and .NET 6 environments, helping developers ensure consistent barcode quality and readability.
// Prompt: Create a test suite that validates barcode generation across .NET Framework, .NET Core, and .NET 6 runtimes.
// Tags: barcode generation, barcode validation, code128, qr, datamatrix, pdf417, aztec, aspose.barcode, .net framework, .net core, .net 6

using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a simple test suite that generates barcodes of multiple symbologies,
/// saves them to disk, and validates them by reading the generated images back.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the test suite. Generates barcodes, saves them, and verifies readability.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the test suite output
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeTestSuite_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define test cases: each tuple contains the symbology name and sample code text
        var testCases = new List<(string SymName, string CodeText)>
        {
            ("Code128", "ABC123456"),
            ("QR", "https://example.com"),
            ("DataMatrix", "SampleDM"),
            ("Pdf417", "PDF417 Sample Text"),
            ("Aztec", "AztecCode")
        };

        // Store generated file paths for later verification
        var generatedFiles = new List<(string SymName, string FilePath, string CodeText)>();

        // ------------------------------------------------------------
        // Generate barcodes for each test case and save them as PNG
        // ------------------------------------------------------------
        foreach (var (symName, codeText) in testCases)
        {
            // Resolve the symbology name to a BaseEncodeType instance
            BaseEncodeType encodeType = ResolveEncodeType(symName);
            if (encodeType == null)
            {
                Console.WriteLine($"Unknown symbology: {symName}");
                continue;
            }

            // Build a unique file path for the generated image
            string filePath = Path.Combine(tempFolder, $"{symName}_{Guid.NewGuid().ToString("N")}.png");

            // Create and configure the barcode generator
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Optional visual settings
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Resolution = 300f;

                // Save the barcode image to the specified file
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Record the generated file for later validation
            generatedFiles.Add((symName, filePath, codeText));
            Console.WriteLine($"Generated {symName} barcode at: {filePath}");
        }

        // ------------------------------------------------------------
        // Validate generated barcodes by reading them back
        // ------------------------------------------------------------
        int successCount = 0;
        int failureCount = 0;

        foreach (var (symName, filePath, originalText) in generatedFiles)
        {
            // Ensure the file exists before attempting to read
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File missing: {filePath}");
                failureCount++;
                continue;
            }

            // Use BarCodeReader to decode the saved image
            using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
            {
                // Read all barcodes found in the image
                var results = reader.ReadBarCodes();

                // Check if a barcode was successfully read and contains text
                if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
                {
                    Console.WriteLine($"Read success for {symName}: Detected type = {results[0].CodeTypeName}");
                    successCount++;
                }
                else
                {
                    Console.WriteLine($"Read failed for {symName}");
                    failureCount++;
                }
            }
        }

        // Summarize test suite results
        Console.WriteLine();
        Console.WriteLine($"Test suite completed. Success: {successCount}, Failure: {failureCount}");
        Console.WriteLine($"Generated files are located in: {tempFolder}");
    }

    // Resolve a symbology name to a BaseEncodeType using reflection
    private static BaseEncodeType ResolveEncodeType(string symbologyName)
    {
        var field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static);
        if (field == null)
        {
            return null;
        }
        return field.GetValue(null) as BaseEncodeType;
    }
}