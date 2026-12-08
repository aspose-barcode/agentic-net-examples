// Title: Generate Code128 barcode with custom font and alternative font settings
// Description: Demonstrates how to register a custom TrueType font, apply it to a Code128 barcode, then switch to a different font family using manual font mode, saving both images as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on font management and CodeText customization. It showcases the use of BarcodeGenerator, CodeTextParameters, FontMode, and Aspose.Drawing font collections—common tasks for developers needing precise control over barcode text appearance in .NET applications.
// Prompt: After registering a font, change CodeTextParameters.Font.FamilyName to another family and regenerate barcode as "code128_altfont.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: barcode, code128, font, manual, png, aspose.barcode, aspose.drawing, generation

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

/// <summary>
/// Demonstrates barcode generation with custom and alternative fonts using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates two Code128 barcodes: one with default font settings and another with a manually specified font family.
    /// </summary>
    static void Main()
    {
        // Define output file paths for the two barcode images
        string outputPath1 = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");
        string outputPath2 = Path.Combine(Directory.GetCurrentDirectory(), "code128_altfont.png");

        // Attempt to register a custom TrueType font if the file exists in the current directory
        string customFontPath = Path.Combine(Directory.GetCurrentDirectory(), "CustomFont.ttf");
        if (File.Exists(customFontPath))
        {
            RegisterFontFromFile(customFontPath);
        }
        else
        {
            Console.WriteLine($"Font file not found: {customFontPath}. Continuing with default fonts.");
        }

        // Create a Code128 barcode generator with initial text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set basic barcode appearance parameters
            generator.Parameters.Barcode.XDimension.Pixels = 3;
            generator.Parameters.Barcode.BarHeight.Pixels = 80;

            // Save the first barcode using default font settings
            generator.Save(outputPath1, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode saved to {outputPath1}");

            // Switch to manual font mode and specify an alternative font family
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            // Use "Courier New" as the fallback font; if the custom font was registered, its name can be used instead
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Courier New";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

            // Save the second barcode with the alternative font configuration
            generator.Save(outputPath2, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode with alternative font saved to {outputPath2}");
        }
    }

    // Registers a font from a file into Aspose.Drawing's private font collection
    private static void RegisterFontFromFile(string fontFile)
    {
        using (Stream fontStream = new FileStream(fontFile, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            RegisterFontFromStream(fontStream);
        }
    }

    // Registers a font from a stream into Aspose.Drawing's private font collection
    private static void RegisterFontFromStream(Stream fontStream)
    {
        // Load font into a private collection
        PrivateFontCollection privateCollection = new PrivateFontCollection();
        AddFontData(privateCollection, fontStream);

        // Register the private collection with the installed fonts collection
        InstalledFontCollection installed = new InstalledFontCollection();
        installed.AddFamilies(privateCollection.Families);
    }

    // Reads font data from a stream and adds it to the provided PrivateFontCollection
    private static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
    {
        byte[] fontData = new byte[fontStream.Length];
        fontStream.Position = 0;
        fontStream.Read(fontData, 0, fontData.Length);

        IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
        try
        {
            Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
            privateCollection.AddMemoryFont(dataPointer, fontData.Length);
        }
        finally
        {
            Marshal.FreeHGlobal(dataPointer);
        }
    }
}