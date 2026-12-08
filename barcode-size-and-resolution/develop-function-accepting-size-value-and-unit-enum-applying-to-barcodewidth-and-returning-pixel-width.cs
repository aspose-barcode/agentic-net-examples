// Title: Barcode Width Conversion Example
// Description: Shows how to set the barcode image width using various measurement units and retrieve the resulting pixel width.
// Category-Description: This example belongs to the Aspose.BarCode image generation and sizing category. It demonstrates using the BarcodeGenerator and its Parameters.ImageWidth property to specify dimensions in pixels, millimeters, inches, points, or document units. Developers often need to control barcode size for different output media, ensuring consistent rendering across formats.
// Prompt: Develop function accepting size value and unit enum, applying to BarCodeWidth and returning pixel width.
// Tags: barcode, width, unit conversion, imagewidth, aspose.barcode, code128, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

namespace BarcodeWidthExample
{
    /// <summary>
    /// Demonstrates setting barcode width in different units and obtaining the pixel width.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Generates a simple Code128 barcode, applies the specified width unit, and returns the calculated pixel width.
        /// </summary>
        /// <param name="size">The numeric size value to apply.</param>
        /// <param name="unit">The measurement unit for the size.</param>
        /// <returns>The barcode image width expressed in pixels.</returns>
        static float GetPixelWidth(float size, UnitEnum unit)
        {
            // Create a barcode generator with dummy text; the actual content is irrelevant for width calculation.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345"))
            {
                // Ensure the manually set width is respected by disabling automatic sizing.
                generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

                // Apply the size according to the specified unit.
                switch (unit)
                {
                    case UnitEnum.Pixels:
                        generator.Parameters.ImageWidth.Pixels = size;
                        break;
                    case UnitEnum.Millimeters:
                        generator.Parameters.ImageWidth.Millimeters = size;
                        break;
                    case UnitEnum.Inches:
                        generator.Parameters.ImageWidth.Inches = size;
                        break;
                    case UnitEnum.Point:
                        generator.Parameters.ImageWidth.Point = size;
                        break;
                    case UnitEnum.Document:
                        generator.Parameters.ImageWidth.Document = size;
                        break;
                    default:
                        throw new ArgumentException("Unsupported unit.", nameof(unit));
                }

                // Return the calculated pixel width after the unit conversion.
                return generator.Parameters.ImageWidth.Pixels;
            }
        }

        /// <summary>
        /// Entry point of the example; prints pixel widths for various unit inputs.
        /// </summary>
        static void Main()
        {
            float widthPixels = GetPixelWidth(200f, UnitEnum.Pixels);
            Console.WriteLine($"200 Pixels => {widthPixels} Pixels");

            float widthMillimeters = GetPixelWidth(20f, UnitEnum.Millimeters);
            Console.WriteLine($"20 Millimeters => {widthMillimeters} Pixels");

            float widthInches = GetPixelWidth(2f, UnitEnum.Inches);
            Console.WriteLine($"2 Inches => {widthInches} Pixels");

            float widthPoints = GetPixelWidth(72f, UnitEnum.Point);
            Console.WriteLine($"72 Points => {widthPoints} Pixels");

            float widthDocument = GetPixelWidth(60f, UnitEnum.Document);
            Console.WriteLine($"60 Document units => {widthDocument} Pixels");
        }
    }

    /// <summary>
    /// Enumeration of supported measurement units for barcode width.
    /// </summary>
    enum UnitEnum
    {
        Pixels,
        Millimeters,
        Inches,
        Point,
        Document
    }
}