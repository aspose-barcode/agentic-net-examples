// Title: Validate GS1 Composite barcode generation and verification
// Description: Demonstrates generating a GS1 Composite barcode, saving it as PNG, and validating the decoded components against the original data using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on GS1 Composite symbology. It showcases the use of BarcodeGenerator for creating GS1 Composite barcodes, BarCodeReader for decoding, and the Extended.GS1CompositeBar properties to access linear and 2D components. Developers working with GS1 standards often need to generate composite barcodes and verify their compliance, making this pattern useful for inventory, logistics, and retail applications.
// Prompt: Validate generated GS1 Composite barcode against GS1 specification using the library's validation API.
// Tags: gs1 composite barcode, generation, recognition, validation, aspose.barcode, c#, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a GS1 Composite barcode, saves it to a temporary file,
/// reads it back using the recognition API, and validates that the decoded components
/// match the original input values.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, saving, reading, and validation.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output file path in the system temporary directory.
        // --------------------------------------------------------------------
        string outputPath = Path.Combine(Path.GetTempPath(), "GS1Composite.png");

        // --------------------------------------------------------------------
        // Define the GS1 Composite code text.
        // Linear component (GS1-128) and 2D component (CC-A) are separated by '|'.
        // --------------------------------------------------------------------
        string linearComponent = "(01)01234567890128"; // valid GTIN-14
        string twoDComponent = "(10)ABCD1234";
        string codeText = $"{linearComponent}|{twoDComponent}";

        // --------------------------------------------------------------------
        // Generate the GS1 Composite barcode and save it as a PNG image.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set barcode appearance and component types.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the image file was created successfully.
        // --------------------------------------------------------------------
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read and validate the generated barcode using the recognition API.
        // --------------------------------------------------------------------
        BaseDecodeType decodeType = DecodeType.GS1CompositeBar;
        using (var reader = new BarCodeReader(outputPath, decodeType))
        {
            bool validationPassed = false;

            // Iterate through all detected barcodes (should be only one).
            foreach (var result in reader.ReadBarCodes())
            {
                // Extract decoded linear and 2D component texts and their types.
                string readLinear = result.Extended.GS1CompositeBar.OneDCodeText;
                string readTwoD = result.Extended.GS1CompositeBar.TwoDCodeText;
                string readLinearType = result.Extended.GS1CompositeBar.OneDType.ToString();
                string readTwoDType = result.Extended.GS1CompositeBar.TwoDType.ToString();

                // Output decoded information.
                Console.WriteLine($"Detected Linear Component Type: {readLinearType}");
                Console.WriteLine($"Detected Linear Component Text: {readLinear}");
                Console.WriteLine($"Detected 2D Component Type: {readTwoDType}");
                Console.WriteLine($"Detected 2D Component Text: {readTwoD}");

                // Compare decoded values with the original input.
                bool linearMatch = string.Equals(readLinear, linearComponent, StringComparison.Ordinal);
                bool twoDMatch = string.Equals(readTwoD, twoDComponent, StringComparison.Ordinal);
                validationPassed = linearMatch && twoDMatch;

                // Report validation result for this barcode.
                Console.WriteLine(validationPassed
                    ? "Validation succeeded: decoded components match original."
                    : "Validation failed: decoded components do not match original.");
            }

            // If no barcode was detected or validation failed, inform the user.
            if (!validationPassed)
            {
                Console.WriteLine("No barcode detected or validation failed.");
            }
        }

        // --------------------------------------------------------------------
        // Clean up the generated image file (optional).
        // --------------------------------------------------------------------
        try
        {
            File.Delete(outputPath);
        }
        catch
        {
            // Ignore any errors during cleanup.
        }
    }
}