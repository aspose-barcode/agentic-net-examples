// Title: GS1 Composite Barcode Linear Component Type Integration Test
// Description: Demonstrates generating GS1 Composite barcodes with various linear component types and verifies that the generated image correctly reflects the selected type.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on GS1 Composite barcodes. It showcases the use of BarcodeGenerator, BarCodeReader, and related parameter classes such as GS1CompositeBar to create composite symbols, change linear component types, and validate them. Developers working with GS1 standards, composite symbologies, or needing automated verification of barcode properties will find this pattern useful.
// Prompt: Write integration test confirming linear component type changes reflect correctly in the final GS1 Composite image.
// Tags: gs1 composite, linear component type, barcode generation, barcode recognition, aspose.barcode, integration test, png output

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that generates GS1 Composite barcodes with different linear component types,
/// saves them as PNG files, and validates the linear type via barcode recognition.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, iterates over linear types, generates barcodes,
    /// reads them back, and reports detection results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for test files
        string tempFolder = Path.Combine(Path.GetTempPath(), "GS1CompositeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Mapping of linear component types to valid linear code texts
        var linearCodeMap = new Dictionary<BaseEncodeType, string>
        {
            { EncodeTypes.EAN8, "12345670" },
            { EncodeTypes.UPCA, "001234567890" },
            { EncodeTypes.EAN13, "2001234567893" },
            { EncodeTypes.UPCE, "04252614" },
            { EncodeTypes.GS1Code128, "(01)01234567890128" },
            { EncodeTypes.DatabarOmniDirectional, "(01)24012345678905" },
            { EncodeTypes.DatabarStackedOmniDirectional, "(01)24012345678905" },
            { EncodeTypes.DatabarStacked, "(01)24012345678905" }
        };

        // 2D component part (common for all tests)
        const string twoDPart = "(10)ABCD0123(240)0123456789";

        // Iterate through each linear type, generate and verify the composite barcode
        foreach (var kvp in linearCodeMap)
        {
            BaseEncodeType linearType = kvp.Key;
            string linearText = kvp.Value;
            string fullCodeText = $"{linearText}|{twoDPart}";
            string typeName = linearType.GetType().Name.Replace("EncodeType", "").Replace("EncodeTypes.", "");

            string imagePath = Path.Combine(tempFolder, $"{typeName}.png");

            // Generate GS1 Composite barcode with the specified linear component type
            using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, fullCodeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
                generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;
                generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = linearType;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            // Verify that the linear component type is correctly recognized
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"Failed to create image for {typeName}");
                continue;
            }

            using (var reader = new BarCodeReader(imagePath, DecodeType.GS1CompositeBar))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    var detectedLinearType = result.Extended.GS1CompositeBar.OneDType;
                    bool match = detectedLinearType != null && detectedLinearType.Equals(linearType);
                    Console.WriteLine($"Linear Type Test - Expected: {linearType}, Detected: {detectedLinearType}, Match: {match}");
                }
            }
        }

        // Cleanup: optionally delete the temporary folder
        // Directory.Delete(tempFolder, true);
    }
}