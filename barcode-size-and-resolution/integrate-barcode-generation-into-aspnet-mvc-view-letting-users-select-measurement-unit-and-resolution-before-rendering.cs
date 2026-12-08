// Title: Barcode generation with selectable measurement unit and resolution
// Description: Demonstrates how to generate a Code128 barcode while allowing the user to choose the XDimension measurement unit and image resolution.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and XDimension properties. Typical scenarios include dynamic barcode creation in web applications where users can specify size units (pixels, inches, points, millimeters) and desired DPI for high‑quality rendering. Developers often need to adjust these settings to meet printing or display requirements.
// Prompt: Integrate barcode generation into ASP.NET MVC view, letting users select measurement unit and resolution before rendering.
// Tags: barcode, generation, code128, measurement unit, resolution, aspnet mvc, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode image with configurable
/// XDimension measurement unit and image resolution. Intended to illustrate
/// how such settings could be driven by user input in an ASP.NET MVC view.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses optional command‑line arguments for unit and resolution,
    /// configures the barcode generator accordingly, and saves the resulting PNG image.
    /// </summary>
    /// <param name="args">
    /// args[0] (optional): measurement unit ("Pixels", "Inches", "Point", "Millimeters").
    /// args[1] (optional): image resolution in DPI (positive integer).
    /// </param>
    static void Main(string[] args)
    {
        // Simulate user selection of measurement unit and resolution.
        // In a real MVC app these values would come from form fields.
        string unit = args.Length > 0 ? args[0] : "Millimeters";
        int resolution = (args.Length > 1 && int.TryParse(args[1], out int r) && r > 0) ? r : 300;

        // Determine a sample XDimension value appropriate for the chosen unit.
        float xDimValue;
        switch (unit.Trim().ToLowerInvariant())
        {
            case "pixels":
                xDimValue = 3f;
                break;
            case "inches":
                xDimValue = 0.05f; // 0.05 inches ≈ 1.27 mm
                break;
            case "point":
                xDimValue = 2f; // 2 points (1 point = 1/72 inch)
                break;
            case "millimeters":
            default:
                xDimValue = 2f;
                unit = "Millimeters";
                break;
        }

        // Temporary file path for the generated barcode image.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        // Create and configure the barcode generator.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Apply the selected measurement unit to the XDimension property.
            switch (unit)
            {
                case "Pixels":
                    generator.Parameters.Barcode.XDimension.Pixels = xDimValue;
                    break;
                case "Inches":
                    generator.Parameters.Barcode.XDimension.Inches = xDimValue;
                    break;
                case "Point":
                    generator.Parameters.Barcode.XDimension.Point = xDimValue;
                    break;
                case "Millimeters":
                    generator.Parameters.Barcode.XDimension.Millimeters = xDimValue;
                    break;
            }

            // Set the desired image resolution (dots per inch).
            generator.Parameters.Resolution = resolution;

            // Save the barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output diagnostic information to the console.
        Console.WriteLine($"Barcode generated with XDimension unit: {unit}, value: {xDimValue}");
        Console.WriteLine($"Resolution set to: {resolution} dpi");
        Console.WriteLine($"Image saved to: {outputPath}");
    }
}