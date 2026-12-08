// Title: GS1 Composite Linear Component Type Validation Test
// Description: Demonstrates how to generate a GS1 Composite barcode with different linear components and verifies that the selected component type is correctly recognized.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on GS1 Composite symbology. It shows how to configure the LinearComponentType and TwoDComponentType properties of the GS1CompositeBar parameters, generate PNG images, and use BarCodeReader to validate the encoded 1D component. Developers working with GS1 barcodes, composite symbols, or automated testing of barcode configurations will find this pattern useful.
// Prompt: Create unit test ensuring changing linear component type updates GS1 Composite barcode structure.
// Tags: barcode, gs1 composite, linear component, unit test, aspose.barcode, csharp, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Contains a simple console‑based test that generates GS1 Composite barcodes with different linear components
/// and validates that the generated barcode is recognized with the expected 1D type.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that runs two validation scenarios (EAN13 and UPCA) and reports the results.
    /// </summary>
    static void Main()
    {
        int failures = 0;

        // Test 1: Linear component = EAN13
        string path1 = Path.Combine(Path.GetTempPath(), "gs1comp_ean13.png");
        if (File.Exists(path1)) File.Delete(path1);
        GenerateGs1Composite(path1, EncodeTypes.EAN13, TwoDComponentType.CC_A);
        if (!ValidateLinearComponent(path1, EncodeTypes.EAN13))
        {
            Console.WriteLine("FAILED: Linear component EAN13 not recognized correctly.");
            failures++;
        }
        else
        {
            Console.WriteLine("PASSED: Linear component EAN13 recognized correctly.");
        }

        // Test 2: Linear component = UPCA
        string path2 = Path.Combine(Path.GetTempPath(), "gs1comp_upca.png");
        if (File.Exists(path2)) File.Delete(path2);
        GenerateGs1Composite(path2, EncodeTypes.UPCA, TwoDComponentType.CC_A);
        if (!ValidateLinearComponent(path2, EncodeTypes.UPCA))
        {
            Console.WriteLine("FAILED: Linear component UPCA not recognized correctly.");
            failures++;
        }
        else
        {
            Console.WriteLine("PASSED: Linear component UPCA recognized correctly.");
        }

        // Cleanup temporary files
        try { if (File.Exists(path1)) File.Delete(path1); } catch { }
        try { if (File.Exists(path2)) File.Delete(path2); } catch { }

        // Report overall result
        if (failures > 0)
        {
            Console.WriteLine($"FAILED: {failures} test(s) failed.");
        }
        else
        {
            Console.WriteLine("ALL TESTS PASSED.");
        }
    }

    /// <summary>
    /// Generates a GS1 Composite barcode image with the specified linear and 2‑D component types.
    /// </summary>
    /// <param name="filePath">Full path where the PNG image will be saved.</param>
    /// <param name="linearType">The 1D component type (e.g., EAN13, UPCA).</param>
    /// <param name="twoDType">The 2D component type (e.g., CC_A).</param>
    static void GenerateGs1Composite(string filePath, BaseEncodeType linearType, TwoDComponentType twoDType)
    {
        // Sample valid GTIN‑14 for AI (01) and a simple 2D payload for AI (10)
        string linearPart = "(01)01234567890128";
        string twoDPart = "(10)ABCD0123";
        string codeText = $"{linearPart}|{twoDPart}";

        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the composite components
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = linearType;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = twoDType;

            // Save as PNG
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
    }

    /// <summary>
    /// Validates that the generated barcode contains the expected linear component type.
    /// </summary>
    /// <param name="filePath">Path to the barcode image to be read.</param>
    /// <param name="expectedLinearType">The linear component type that should be detected.</param>
    /// <returns>True if the expected type matches the detected type; otherwise, false.</returns>
    static bool ValidateLinearComponent(string filePath, BaseEncodeType expectedLinearType)
    {
        using (var reader = new BarCodeReader(filePath, DecodeType.GS1CompositeBar))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var oneDType = result.Extended.GS1CompositeBar.OneDType;
                // Compare the type names (both are BaseEncodeType instances)
                if (oneDType != null && oneDType.ToString() == expectedLinearType.ToString())
                {
                    return true;
                }
            }
        }
        return false;
    }
}