// Title: Inches to Millimeters Conversion Helper for Barcode Generation
// Description: Demonstrates helper methods that convert between inches and millimeters and uses them to set barcode XDimension in Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode dimensions using different measurement units. It showcases the BarcodeGenerator class, EncodeTypes, and the XDimension property, which developers frequently adjust for size‑specific printing or display requirements.
// Prompt: Create helper method converting values between Inches and Millimeters for barcode size calculations.
// Tags: barcode, conversion, inches, millimeters, size, aspose.barcode, generation, helper

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates conversion helpers and barcode generation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Converts a value in inches to millimeters.
    /// </summary>
    /// <param name="inches">The measurement in inches.</param>
    /// <returns>The equivalent measurement in millimeters.</returns>
    static float InchesToMillimeters(float inches)
    {
        return inches * 25.4f;
    }

    /// <summary>
    /// Converts a value in millimeters to inches.
    /// </summary>
    /// <param name="millimeters">The measurement in millimeters.</param>
    /// <returns>The equivalent measurement in inches.</returns>
    static float MillimetersToInches(float millimeters)
    {
        return millimeters / 25.4f;
    }

    /// <summary>
    /// Entry point that showcases conversion helpers and creates sample barcodes with dimensions specified in inches and millimeters.
    /// </summary>
    static void Main()
    {
        // Sample conversion output
        float inches = 0.5f;
        float mm = InchesToMillimeters(inches);
        Console.WriteLine($"{inches} inches = {mm} millimeters");
        Console.WriteLine($"{mm} millimeters = {MillimetersToInches(mm)} inches");

        // Prepare output folder
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Generate barcode using inches for XDimension
        string pathInches = Path.Combine(outputDir, "Barcode_Inches.png");
        using (var generatorInches = new BarcodeGenerator(EncodeTypes.Code128, "INCHES"))
        {
            // Set XDimension in inches (0.1 inch)
            generatorInches.Parameters.Barcode.XDimension.Inches = 0.1f;
            generatorInches.Save(pathInches, BarCodeImageFormat.Png);
        }

        // Generate barcode using millimeters (converted from inches) for XDimension
        string pathMillimeters = Path.Combine(outputDir, "Barcode_Millimeters.png");
        using (var generatorMm = new BarcodeGenerator(EncodeTypes.Code128, "MILLIMETERS"))
        {
            // Convert 0.1 inch to millimeters and assign to XDimension
            generatorMm.Parameters.Barcode.XDimension.Millimeters = InchesToMillimeters(0.1f);
            generatorMm.Save(pathMillimeters, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcodes were saved
        Console.WriteLine($"Barcodes saved to: {outputDir}");
    }
}