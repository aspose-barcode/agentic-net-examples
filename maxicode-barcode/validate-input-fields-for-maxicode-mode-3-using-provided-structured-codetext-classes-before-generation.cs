// Title: Validate and Generate MaxiCode Mode 3 Barcode with Structured Codetext
// Description: Demonstrates how to validate input fields and generate a MaxiCode Mode 3 barcode using Aspose.BarCode's structured codetext classes.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on MaxiCode symbology. It showcases the use of ComplexBarcodeGenerator together with MaxiCodeCodetextMode3 and MaxiCodeStandardSecondMessage classes to create a valid barcode. Developers working with shipping, logistics, or inventory systems often need to validate data before generating MaxiCode Mode 3 barcodes for automated scanning.
// Prompt: Validate input fields for MaxiCode Mode 3 using the provided structured codetext classes before generation.
// Tags: maxicode, validation, generation, png, complexbarcodegenerator, maxicodecodetextmode3, maxicodestandardsecondmessage

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Provides an example of validating input data and generating a MaxiCode Mode 3 barcode
/// using Aspose.BarCode's structured codetext classes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Validates sample data and attempts to generate a MaxiCode Mode 3 barcode.
    /// </summary>
    static void Main()
    {
        // Sample valid data for MaxiCode Mode 3
        string postalCode = "B1050";
        int countryCode = 56;
        int serviceCategory = 999;
        string secondMessage = "Second message";

        try
        {
            // Validate inputs and generate the barcode
            ValidateAndGenerateMaxiCodeMode3(postalCode, countryCode, serviceCategory, secondMessage);
            Console.WriteLine("MaxiCode Mode 3 barcode generated successfully.");
        }
        catch (Exception ex)
        {
            // Output any validation or generation errors
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Validates the provided fields and generates a MaxiCode Mode 3 barcode saved as a PNG file.
    /// </summary>
    /// <param name="postalCode">Postal code (non‑empty string).</param>
    /// <param name="countryCode">Country code (non‑negative integer).</param>
    /// <param name="serviceCategory">Service category (non‑negative integer).</param>
    /// <param name="secondMessage">Second message (non‑empty string).</param>
    static void ValidateAndGenerateMaxiCodeMode3(string postalCode, int countryCode, int serviceCategory, string secondMessage)
    {
        // Basic validation of input fields
        if (string.IsNullOrWhiteSpace(postalCode))
            throw new ArgumentException("PostalCode must be a non‑empty string.", nameof(postalCode));

        if (countryCode < 0)
            throw new ArgumentOutOfRangeException(nameof(countryCode), "CountryCode must be non‑negative.");

        if (serviceCategory < 0)
            throw new ArgumentOutOfRangeException(nameof(serviceCategory), "ServiceCategory must be non‑negative.");

        if (string.IsNullOrWhiteSpace(secondMessage))
            throw new ArgumentException("SecondMessage must be a non‑empty string.", nameof(secondMessage));

        // Build the structured codetext for MaxiCode Mode 3
        var maxiCodeCodetext = new MaxiCodeCodetextMode3
        {
            PostalCode = postalCode,
            CountryCode = countryCode,
            ServiceCategory = serviceCategory
        };

        // Attach the second message using the standard message class
        var standardSecondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = secondMessage
        };
        maxiCodeCodetext.SecondMessage = standardSecondMessage;

        // Define output file path
        string outputPath = Path.Combine(Path.GetTempPath(), "MaxiCodeMode3.png");

        // Generate the barcode and save it as PNG
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}