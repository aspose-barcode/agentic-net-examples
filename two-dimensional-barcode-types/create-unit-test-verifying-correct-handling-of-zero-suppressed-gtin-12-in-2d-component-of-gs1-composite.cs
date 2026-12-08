// Title: Unit Test for Zero‑Suppressed GTIN‑12 in GS1 Composite 2D Component
// Description: Demonstrates generating a GS1 Composite barcode where the 2D component contains a zero‑suppressed GTIN‑12, then reads it back to verify correct handling.
// Category-Description: This example belongs to the Aspose.BarCode GS1 Composite operations collection. It shows how to use BarcodeGenerator with EncodeTypes.GS1CompositeBar, configure linear and 2D components, and employ BarCodeReader with DecodeType.GS1CompositeBar to validate the encoded data. Developers working with GS1 standards often need to generate composite barcodes and ensure accurate round‑trip encoding/decoding of AI data such as zero‑suppressed GTINs.
// Prompt: Create a unit test verifying correct handling of zero‑suppressed GTIN‑12 in the 2D component of GS1 Composite.
// Tags: gs1 composite, barcode generation, barcode recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Generates a GS1 Composite barcode with a zero‑suppressed GTIN‑12 in the 2D component,
/// then reads the barcode to verify that both linear and 2D components are correctly encoded.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, saving, and verification of the barcode.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a temporary folder for the generated barcode image
        // ------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "GS1CompositeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "gs1composite.png");

        // ------------------------------------------------------------
        // Define GTIN‑12 and its zero‑suppressed 14‑digit representation
        // ------------------------------------------------------------
        string gtin12 = "123456789012";
        string gtin12ZeroSuppressed = "00" + gtin12; // prepend two zeros to make 14 digits

        // ------------------------------------------------------------
        // Build the linear component (valid GTIN‑14) and the 2D component
        // ------------------------------------------------------------
        string linearComponent = "(01)01234567890128";               // AI (01) with GTIN‑14
        string twoDComponent = "(01)" + gtin12ZeroSuppressed;      // AI (01) with zero‑suppressed GTIN‑12

        // ------------------------------------------------------------
        // Combine linear and 2D components into the full GS1 Composite code text
        // ------------------------------------------------------------
        string compositeCodeText = $"{linearComponent}|{twoDComponent}";

        // ------------------------------------------------------------
        // Generate the GS1 Composite barcode image
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, compositeCodeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Verify the generated barcode by reading it back
        // ------------------------------------------------------------
        bool testPassed = false;
        if (File.Exists(imagePath))
        {
            using (var reader = new BarCodeReader(imagePath, DecodeType.GS1CompositeBar))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    string readLinear = result.Extended.GS1CompositeBar.OneDCodeText;
                    string readTwoD = result.Extended.GS1CompositeBar.TwoDCodeText;

                    if (readLinear == linearComponent && readTwoD == twoDComponent)
                    {
                        testPassed = true;
                    }
                    else
                    {
                        Console.WriteLine($"FAILURE: Expected Linear='{linearComponent}', Got='{readLinear}'");
                        Console.WriteLine($"FAILURE: Expected 2D='{twoDComponent}', Got='{readTwoD}'");
                    }
                    break; // only need the first result
                }
            }
        }
        else
        {
            Console.WriteLine("FAILURE: Generated image file not found.");
        }

        // ------------------------------------------------------------
        // Output the test result
        // ------------------------------------------------------------
        Console.WriteLine(testPassed
            ? "PASSED: Zero‑suppressed GTIN‑12 correctly handled in 2D component."
            : "FAILED: Zero‑suppressed GTIN‑12 handling verification failed.");
    }
}