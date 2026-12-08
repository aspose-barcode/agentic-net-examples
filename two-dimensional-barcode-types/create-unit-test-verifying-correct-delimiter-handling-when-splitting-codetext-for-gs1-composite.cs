// Title: GS1 Composite Barcode Generation and Delimiter Verification
// Description: Generates a GS1 Composite barcode containing linear and 2D components, then reads it back to confirm the delimiter correctly splits the CodeText into its parts.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on GS1 Composite barcodes. It demonstrates using BarcodeGenerator to create a composite symbol, configuring linear and 2D component types, and employing BarCodeReader to decode and access the Extended.GS1CompositeBar properties. Developers often need to validate delimiter handling when encoding combined data for inventory and logistics applications.
// Prompt: Create unit test verifying correct delimiter handling when splitting CodeText for GS1 Composite.
// Tags: barcode, gs1, composite, generation, recognition, unit-test, csharp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode, reading it back,
/// and verifying that the delimiter correctly separates the linear and 2D parts of the CodeText.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, validates delimiter handling, and cleans up.
    /// </summary>
    static void Main()
    {
        // Prepare the linear and 2D components of the GS1 Composite CodeText.
        string linearPart = "(01)01234567890128";
        string twoDPart = "(21)A12345678";
        string codeText = $"{linearPart}|{twoDPart}";

        // Define a temporary file path for the generated barcode image.
        string tempPath = Path.Combine(Path.GetTempPath(), "gs1composite_test.png");

        // Generate the GS1 Composite barcode with specific component types and settings.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;
            generator.Save(tempPath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image file was successfully created.
        if (!File.Exists(tempPath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Read the barcode and validate that the delimiter split the CodeText correctly.
        using (BarCodeReader reader = new BarCodeReader(tempPath, DecodeType.GS1CompositeBar))
        {
            bool testPassed = false;

            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Extract the linear (1D) and 2D parts from the decoded result.
                string oneD = result.Extended.GS1CompositeBar.OneDCodeText;
                string twoD = result.Extended.GS1CompositeBar.TwoDCodeText;

                // Compare the extracted parts with the original input values.
                if (oneD == linearPart && twoD == twoDPart)
                {
                    testPassed = true;
                }
                else
                {
                    Console.WriteLine("Unexpected split values:");
                    Console.WriteLine($"OneDCodeText: {oneD}");
                    Console.WriteLine($"TwoDCodeText: {twoD}");
                }
            }

            // Output the test result.
            Console.WriteLine(testPassed
                ? "Delimiter handling test passed."
                : "Delimiter handling test failed.");
        }

        // Clean up the temporary barcode image file.
        try
        {
            File.Delete(tempPath);
        }
        catch
        {
            // Ignore any errors that occur during cleanup.
        }
    }
}