// Title: Generate Code128 Barcode with Bold Custom Font Loaded from Stream
// Description: Demonstrates loading a TrueType font from a file stream, applying a bold style, and generating a Code128 barcode saved as PNG.
// Category-Description: This example belongs to the Aspose.BarCode .NET Standard/Core font handling category. It shows how to register a custom font at runtime using FontMode.Manual, configure barcode text font properties, and produce a barcode image. Developers working with barcode generation often need to embed custom fonts for branding or compliance, and this pattern illustrates the typical API usage of BarcodeGenerator, FontMode, and Aspose.Drawing font collections.
// Prompt: Load a custom font from a stream, set FontStyle.Bold, generate barcode, and save as "code128_bold_stream.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode, custom font, bold, fontmode.manual, png, aspose.barcode, .net

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

/// <summary>
/// Demonstrates loading a custom font from a stream, setting bold style, generating a Code128 barcode, and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the font, registers it, configures the barcode generator, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Path to the custom TrueType font file.
        const string fontPath = "customfont.ttf";

        // Verify that the font file exists before proceeding.
        if (!File.Exists(fontPath))
        {
            Console.WriteLine($"Font file not found: {fontPath}");
            return;
        }

        // Register the font from a file stream and obtain its family name.
        string familyName;
        using (FileStream fontStream = new FileStream(fontPath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            familyName = RegisterFontFromStream(fontStream);
        }

        // Ensure the font was successfully registered.
        if (string.IsNullOrEmpty(familyName))
        {
            Console.WriteLine("Failed to register font.");
            return;
        }

        // Create a barcode generator for Code128 symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose.BarCode"))
        {
            // Use manual font mode to apply the custom font.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Set the custom font family, bold style, and size.
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = familyName;
            generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

            // Save the generated barcode as a PNG image.
            generator.Save("code128_bold_stream.png", BarCodeImageFormat.Png);
        }

        Console.WriteLine("Barcode saved as code128_bold_stream.png");
    }

    /// <summary>
    /// Registers a TrueType font from the provided stream into the private font collection and returns its family name.
    /// </summary>
    /// <param name="fontStream">Stream containing the font data.</param>
    /// <returns>The name of the registered font family, or null if registration fails.</returns>
    static string RegisterFontFromStream(Stream fontStream)
    {
        // Create a private font collection to hold the custom font.
        PrivateFontCollection privateCollection = new PrivateFontCollection();

        // Read the entire font data into a byte array.
        byte[] fontData = new byte[fontStream.Length];
        fontStream.Position = 0;
        fontStream.Read(fontData, 0, fontData.Length);

        // Allocate unmanaged memory and copy the font data.
        IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
        try
        {
            Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
            // Add the font from memory to the private collection.
            privateCollection.AddMemoryFont(dataPointer, fontData.Length);
        }
        finally
        {
            // Free the unmanaged memory to avoid leaks.
            Marshal.FreeHGlobal(dataPointer);
        }

        // Merge the private collection into the installed fonts collection.
        InstalledFontCollection installed = new InstalledFontCollection();
        installed.AddFamilies(privateCollection.Families);

        // Return the first family name if available.
        if (privateCollection.Families.Length > 0)
        {
            return privateCollection.Families[0].Name;
        }

        return null;
    }
}