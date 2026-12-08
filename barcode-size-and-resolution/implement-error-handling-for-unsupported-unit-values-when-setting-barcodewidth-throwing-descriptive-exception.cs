// Title: Setting Barcode Image Width with Unit Validation
// Description: Demonstrates how to set the barcode image width using different measurement units and validates input values.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure image dimensions via the BarcodeGenerator.Parameters.ImageWidth property. It covers typical use cases such as adjusting barcode size for different output media, handling supported units (Pixels, Points, Millimeters, Inches), and implementing robust error handling for invalid inputs. Developers working with barcode rendering often need to control image size precisely, making this pattern essential for creating scalable, high‑quality barcodes.
// Prompt: Implement error handling for unsupported unit values when setting BarCodeWidth, throwing descriptive exception.
// Tags: barcode, image width, unit validation, aspose.barcode, generation, png

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode and demonstrates
/// setting the image width with unit validation and error handling.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes with valid and invalid width settings,
    /// showcasing exception handling for unsupported units and invalid values.
    /// </summary>
    static void Main()
    {
        // Sample barcode text to encode
        string codeText = "Sample123";

        // Create a barcode generator for Code128 symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Enable automatic image width handling based on the nearest size
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

            // ------------------------------------------------------------
            // Valid width setting using Pixels unit
            // ------------------------------------------------------------
            try
            {
                SetBarcodeWidth(generator, 300f, "Pixels");
                generator.Save("valid_width.png", BarCodeImageFormat.Png);
                Console.WriteLine("Barcode saved with valid width.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error (valid case): {ex.Message}");
            }

            // ------------------------------------------------------------
            // Invalid unit example – should trigger ArgumentException
            // ------------------------------------------------------------
            try
            {
                SetBarcodeWidth(generator, 200f, "Centimeters");
                generator.Save("invalid_unit.png", BarCodeImageFormat.Png);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught expected exception: {ex.Message}");
            }

            // ------------------------------------------------------------
            // Invalid value example – should trigger ArgumentOutOfRangeException
            // ------------------------------------------------------------
            try
            {
                SetBarcodeWidth(generator, -50f, "Points");
                generator.Save("invalid_value.png", BarCodeImageFormat.Png);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught expected exception: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Sets the barcode image width using the specified measurement unit.
    /// Validates the width value and unit, throwing descriptive exceptions for invalid inputs.
    /// </summary>
    /// <param name="generator">The BarcodeGenerator instance to configure.</param>
    /// <param name="value">The width value; must be greater than zero.</param>
    /// <param name="unit">The measurement unit (Pixels, Points, Millimeters, Inches).</param>
    static void SetBarcodeWidth(BarcodeGenerator generator, float value, string unit)
    {
        // Ensure the width value is positive
        if (value <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Width value must be greater than zero.");
        }

        // Apply the width based on the specified unit
        if (string.Equals(unit, "Pixels", StringComparison.OrdinalIgnoreCase))
        {
            generator.Parameters.ImageWidth.Pixels = value;
        }
        else if (string.Equals(unit, "Points", StringComparison.OrdinalIgnoreCase))
        {
            generator.Parameters.ImageWidth.Point = value;
        }
        else if (string.Equals(unit, "Millimeters", StringComparison.OrdinalIgnoreCase))
        {
            generator.Parameters.ImageWidth.Millimeters = value;
        }
        else if (string.Equals(unit, "Inches", StringComparison.OrdinalIgnoreCase))
        {
            generator.Parameters.ImageWidth.Inches = value;
        }
        else
        {
            // Throw a clear exception for unsupported units
            throw new ArgumentException(
                $"Unsupported unit '{unit}'. Supported units are Pixels, Points, Millimeters, Inches.",
                nameof(unit));
        }
    }
}