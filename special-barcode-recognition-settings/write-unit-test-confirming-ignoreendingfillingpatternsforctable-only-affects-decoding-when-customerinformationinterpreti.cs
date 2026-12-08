// Title: IgnoreEndingFillingPatternsForCTable decoding behavior test
// Description: Demonstrates how the IgnoreEndingFillingPatternsForCTable setting influences decoding of Australia Post barcodes when using the CTable interpreting type.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on Australia Post symbology. It showcases the use of BarcodeGenerator, BarCodeReader, and related settings such as CustomerInformationInterpretingType and IgnoreEndingFillingPatternsForCTable. Developers often need to control filler pattern handling during decoding to meet postal standards, making this pattern common in postal automation scenarios.
// Prompt: Write a unit test confirming IgnoreEndingFillingPatternsForCTable only affects decoding when CustomerInformationInterpretingType is CTable.
// Tags: australia post, barcode generation, barcode recognition, ctable, filling patterns, ignoreendingfillingpatternsforctable, unit test, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates the effect of IgnoreEndingFillingPatternsForCTable on decoding Australia Post barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a barcode, decodes it under different settings, and validates the behavior.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for test artifacts
        string tempFolder = Path.Combine(Path.GetTempPath(), "AustraliaPostTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate an Australia Post barcode using CTable encoding and a filler pattern
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567END"))
        {
            gen.Parameters.Barcode.XDimension.Pixels = 4;
            gen.Parameters.Barcode.BarHeight.Pixels = 50;
            gen.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;
            gen.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("FAILED: Barcode image was not created.");
            return;
        }

        // Decode with IgnoreEndingFillingPatternsForCTable = true (CTable)
        string textIgnore = ReadCodeText(barcodePath, CustomerInformationInterpretingType.CTable, true);

        // Decode with IgnoreEndingFillingPatternsForCTable = false (CTable)
        string textNoIgnore = ReadCodeText(barcodePath, CustomerInformationInterpretingType.CTable, false);

        // Decode with a different interpreting type (NTable) where the property should have no effect
        string textNTable = ReadCodeText(barcodePath, CustomerInformationInterpretingType.NTable, true);

        // Evaluate test conditions
        bool conditionA = !string.IsNullOrEmpty(textIgnore) && !string.IsNullOrEmpty(textNoIgnore);
        bool conditionB = textIgnore != textNoIgnore; // property changes result for CTable
        bool conditionC = textIgnore == textNTable;   // property has no effect when not CTable

        if (conditionA && conditionB && conditionC)
        {
            Console.WriteLine("PASS: IgnoreEndingFillingPatternsForCTable affects decoding only for CTable.");
            Console.WriteLine($"CTable with ignore:true => {textIgnore}");
            Console.WriteLine($"CTable with ignore:false => {textNoIgnore}");
            Console.WriteLine($"NTable (ignore:true) => {textNTable}");
        }
        else
        {
            Console.WriteLine("FAIL: Test conditions not met.");
            Console.WriteLine($"CTable with ignore:true => {textIgnore ?? "null"}");
            Console.WriteLine($"CTable with ignore:false => {textNoIgnore ?? "null"}");
            Console.WriteLine($"NTable (ignore:true) => {textNTable ?? "null"}");
        }

        // Cleanup temporary files and folder
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Suppress any cleanup errors
        }
    }

    /// <summary>
    /// Reads the barcode text from an image using specified interpreting type and filler‑pattern handling.
    /// </summary>
    /// <param name="imagePath">Path to the barcode image.</param>
    /// <param name="interpretingType">Customer information interpreting type (CTable or NTable).</param>
    /// <param name="ignoreFilling">Whether to ignore ending filling patterns for CTable.</param>
    /// <returns>The decoded barcode text, or null if decoding fails.</returns>
    static string ReadCodeText(string imagePath, CustomerInformationInterpretingType interpretingType, bool ignoreFilling)
    {
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AustraliaPost))
        {
            // Configure decoding settings
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = interpretingType;
            reader.BarcodeSettings.AustraliaPost.IgnoreEndingFillingPatternsForCTable = ignoreFilling;

            // Return the first decoded result
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                return result.CodeText;
            }
        }
        return null;
    }
}