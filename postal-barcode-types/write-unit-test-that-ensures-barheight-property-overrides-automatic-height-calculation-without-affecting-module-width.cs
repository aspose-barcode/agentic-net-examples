// Title: BarHeight Property Override Demonstration
// Description: Shows how setting the BarHeight property on a BarcodeGenerator overrides the automatic height calculation while keeping the module width unchanged.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to control barcode dimensions using the Parameters.Barcode properties. It demonstrates using BarcodeGenerator, setting XDimension for module width, and overriding BarHeight for custom height. Developers often need to fine‑tune barcode size for layout constraints without altering the encoded data.
// Prompt: Write a unit test that ensures BarHeight property overrides automatic height calculation without affecting module width.
// Tags: barcode, code128, barheight, xdimension, dimensions, aspose.barcode, generation, png, unit-test

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates that setting <c>BarHeight</c> on a <see cref="BarcodeGenerator"/>
/// overrides the automatically calculated height while preserving the module width.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates two barcodes – one with default height
    /// and one with a custom <c>BarHeight</c> – then compares their dimensions.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder for generated images
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarHeightTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Paths for the default‑height and custom‑height barcode images
        string pathDefault = Path.Combine(tempFolder, "default.png");
        string pathCustom = Path.Combine(tempFolder, "custom.png");

        // --------------------------------------------------------------------
        // Generate barcode with default BarHeight (automatic calculation)
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            // Fix the module (X) dimension to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(pathDefault, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Generate barcode with overridden BarHeight (custom height)
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            // Keep the same module width as the default barcode
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Set a custom bar height of 80 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 80f;
            generator.Save(pathCustom, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Load the generated images and extract their dimensions
        // --------------------------------------------------------------------
        int widthDefault, heightDefault, widthCustom, heightCustom;

        using (var bmpDefault = new Bitmap(pathDefault))
        {
            widthDefault = bmpDefault.Width;
            heightDefault = bmpDefault.Height;
        }

        using (var bmpCustom = new Bitmap(pathCustom))
        {
            widthCustom = bmpCustom.Width;
            heightCustom = bmpCustom.Height;
        }

        // --------------------------------------------------------------------
        // Verify that the width (module count) is unchanged while the height differs
        // --------------------------------------------------------------------
        bool widthUnchanged = widthDefault == widthCustom;
        bool heightChanged = heightDefault != heightCustom;

        if (widthUnchanged && heightChanged)
        {
            Console.WriteLine("PASS: BarHeight overrides height without affecting module width.");
        }
        else
        {
            Console.WriteLine("FAIL: Unexpected dimensions.");
            Console.WriteLine($"Default - Width: {widthDefault}, Height: {heightDefault}");
            Console.WriteLine($"Custom  - Width: {widthCustom}, Height: {heightCustom}");
        }

        // --------------------------------------------------------------------
        // Cleanup temporary files and folder (optional)
        // --------------------------------------------------------------------
        try
        {
            File.Delete(pathDefault);
            File.Delete(pathCustom);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}