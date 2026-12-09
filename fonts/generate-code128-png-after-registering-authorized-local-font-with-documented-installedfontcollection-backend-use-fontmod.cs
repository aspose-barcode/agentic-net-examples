// Title: Generate Code128 Barcode PNG with Manual Font Registration
// Description: Demonstrates registering a local TrueType font and creating a Code128 barcode saved as a PNG using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to work with custom fonts via the InstalledFontCollection backend. It covers registering fonts manually, configuring FontMode, and generating barcodes with specific visual parameters. Developers often need to embed brand‑specific fonts in barcodes for compliance or branding, making this pattern a common requirement.
// Prompt: Generate a Code128 PNG after registering an authorized local font with the documented InstalledFontCollection backend. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: barcode, code128, png, font registration, manual font mode, aspose.barcode, generation, .net

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

/// <summary>
/// Example program that registers a custom font and generates a Code128 barcode saved as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Registers the font, configures barcode parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Build the full path to the custom TrueType font located in the "fonts" subfolder.
        string fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fonts", "ClaireAmoreth.ttf");

        // Verify that the font file exists before attempting registration.
        if (File.Exists(fontPath))
        {
            try
            {
                // Register the font from the file using the helper class.
                AsposeFontsLoader.RegisterFontFromFile(fontPath);
                Console.WriteLine($"Registered font from {fontPath}");
            }
            catch (Exception ex)
            {
                // Log any registration errors but continue with default system font.
                Console.WriteLine($"Failed to register font: {ex.Message}");
            }
        }
        else
        {
            // Inform the user that the custom font could not be found.
            Console.WriteLine($"Font file not found at {fontPath}. Proceeding with default font.");
        }

        // Define the output path for the generated barcode image.
        string outputPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "code128.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose.BarCode"))
        {
            // Set visual parameters: module width, bar height, and manual font settings.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 80;
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Claire Amoreth";
            generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

            // Save the barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Notify that the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}

/// <summary>
/// Helper class that loads TrueType fonts into the .NET font collections used by Aspose.BarCode.
/// </summary>
public class AsposeFontsLoader
{
    /// <summary>
    /// Registers a font from a file path.
    /// </summary>
    /// <param name="fontName">Full path to the font file.</param>
    public static void RegisterFontFromFile(string fontName)
    {
        using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            RegisterFontFromStream(fontStream);
        }
    }

    /// <summary>
    /// Registers a font from a stream.
    /// </summary>
    /// <param name="fontStream">Stream containing the font data.</param>
    public static void RegisterFontFromStream(Stream fontStream)
    {
        // Load the font into a private collection first.
        PrivateFontCollection collection = new PrivateFontCollection();
        AddFontData(collection, fontStream);

        // Add the loaded families to the installed font collection so Aspose can use them.
        InstalledFontCollection installed = new InstalledFontCollection();
        installed.AddFamilies(collection.Families);
    }

    /// <summary>
    /// Reads font bytes from a stream and adds them to a PrivateFontCollection.
    /// </summary>
    /// <param name="privateCollection">The private font collection to populate.</param>
    /// <param name="fontStream">Stream containing the font data.</param>
    public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
    {
        // Read the entire font file into a byte array.
        byte[] fontData = new byte[fontStream.Length];
        fontStream.Position = 0;
        fontStream.Read(fontData, 0, fontData.Length);

        // Allocate unmanaged memory and copy the font data.
        IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
        try
        {
            Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
            // Register the font from memory.
            privateCollection.AddMemoryFont(dataPointer, fontData.Length);
        }
        finally
        {
            // Ensure the unmanaged memory is released.
            Marshal.FreeHGlobal(dataPointer);
        }
    }
}