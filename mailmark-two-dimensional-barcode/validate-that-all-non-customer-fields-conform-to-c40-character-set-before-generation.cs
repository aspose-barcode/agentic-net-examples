// Title: Validate C40 Character Set for Mailmark 2D Barcode Fields
// Description: Demonstrates how to verify that non‑customer fields conform to the C40 character set before generating a Mailmark 2D barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on validation of data before encoding. It showcases the use of Mailmark2DCodetext, ComplexBarcodeGenerator, and related classes to create a Mailmark 2D barcode. Developers often need to ensure that input data meets specific encoding requirements, such as the C40 character set, to avoid generation errors.
// Prompt: Validate that all non‑customer fields conform to the C40 character set before generation.
// Tags: mailmark2d, c40 validation, barcode generation, aspose.barcode, complexbarcode, data validation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that validates non‑customer fields against the C40 character set
/// and generates a Mailmark 2D barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Checks whether the supplied text contains only characters allowed in the C40 encoding set.
    /// </summary>
    /// <param name="text">The string to validate.</param>
    /// <returns>True if the text is C40‑compatible; otherwise, false.</returns>
    static bool IsC40Valid(string text)
    {
        if (text == null) return false;
        foreach (char c in text)
        {
            // C40 permits digits, uppercase letters, and space.
            if (char.IsDigit(c) || (c >= 'A' && c <= 'Z') || c == ' ')
                continue;
            return false;
        }
        return true;
    }

    /// <summary>
    /// Entry point. Validates fields, constructs the Mailmark2DCodetext object,
    /// and generates a PNG image of the barcode.
    /// </summary>
    static void Main()
    {
        // Sample non‑customer fields for Mailmark 2D barcode.
        string upuCountryID = "JGB ";
        string informationTypeID = "0";
        string versionID = "1";
        string classID = "1";
        int supplyChainID = 384224;
        int itemID = 16563762;
        string destinationPostCodeAndDPS = "EF61AH8T ";
        Mailmark2DType dataMatrixType = Mailmark2DType.Type_7;

        // Group string fields for validation (customer data excluded).
        var fields = new (string Name, string Value)[]
        {
            ("UPUCountryID", upuCountryID),
            ("InformationTypeID", informationTypeID),
            ("VersionID", versionID),
            ("Class", classID),
            ("DestinationPostCodeAndDPS", destinationPostCodeAndDPS)
        };

        // Validate each field against the C40 character set.
        foreach (var (Name, Value) in fields)
        {
            if (!IsC40Valid(Value))
            {
                Console.WriteLine($"Field '{Name}' contains invalid characters for C40 encoding.");
                return;
            }
        }

        // Populate the Mailmark2DCodetext object with validated data.
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = upuCountryID,
            InformationTypeID = informationTypeID,
            VersionID = versionID,
            Class = classID,
            SupplyChainID = supplyChainID,
            ItemID = itemID,
            DestinationPostCodeAndDPS = destinationPostCodeAndDPS,
            DataMatrixType = dataMatrixType
        };

        // Define output path for the generated barcode image.
        string outputPath = Path.Combine(Path.GetTempPath(), "Mailmark2D.png");

        // Generate and save the barcode using ComplexBarcodeGenerator.
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Mailmark 2D barcode generated successfully at: {outputPath}");
    }
}