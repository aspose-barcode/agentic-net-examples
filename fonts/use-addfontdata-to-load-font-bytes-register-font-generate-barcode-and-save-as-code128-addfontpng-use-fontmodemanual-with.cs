// Title: Generate Code128 barcode with custom font using Aspose.BarCode
// Description: Demonstrates loading a TrueType font from file, registering it, and applying it to a Code128 barcode generated with Aspose.BarCode, saved as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode font handling category, illustrating how to use PrivateFontCollection, InstalledFontCollection, and FontMode.Manual to work with custom fonts in .NET Standard/Core. Developers often need to embed specific fonts for barcode text rendering, especially when default system fonts are insufficient or when branding requirements dictate a particular typeface.
// Prompt: Use AddFontData to load font bytes, register font, generate barcode, and save as "code128_addfont.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode generation, png, addfont, fontmode, manual, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Text;

/// <summary>
/// Demonstrates loading a custom font, registering it, and generating a Code128 barcode with that font.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads a custom TrueType font, registers it, creates a Code128 barcode,
    /// applies the custom font (if available), and saves the result as a PNG image.
    /// </summary>
    static void Main()
    {
        // Path to the custom TrueType font file
        string fontPath = "customfont.ttf";
        string fontFamilyName = null;

        // Load and register the custom font if the file exists
        if (File.Exists(fontPath))
        {
            using (FileStream fontStream = new FileStream(fontPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                using (PrivateFontCollection privateCollection = new PrivateFontCollection())
                {
                    // Add the font bytes to the private collection
                    AddFontData(privateCollection, fontStream);

                    // Register the private font with the installed collection so it can be used by the barcode generator
                    InstalledFontCollection installed = new InstalledFontCollection();
                    installed.AddFamilies(privateCollection.Families);

                    // Retrieve the family name of the loaded font for later use
                    if (privateCollection.Families.Length > 0)
                    {
                        fontFamilyName = privateCollection.Families[0].Name;
                    }
                }
            }
        }
        else
        {
            // Inform the user that the custom font was not found; default system font will be used
            Console.WriteLine($"Font file '{fontPath}' not found. Proceeding with default font.");
        }

        // Create a barcode generator for Code128 symbology with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose.BarCode"))
        {
            // Enable manual font mode to allow explicit font selection
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

            // Apply the custom font if it was successfully loaded
            if (!string.IsNullOrEmpty(fontFamilyName))
            {
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = fontFamilyName;
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
            }

            // Optional visual settings for barcode dimensions
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 80;

            // Save the generated barcode image as PNG
            generator.Save("code128_addfont.png", BarCodeImageFormat.Png);
        }

        // Notify that the barcode image has been created
        Console.WriteLine("Barcode generated: code128_addfont.png");
    }

    /// <summary>
    /// Adds font data from a stream to a PrivateFontCollection.
    /// </summary>
    /// <param name="privateCollection">The collection to receive the font.</param>
    /// <param name="fontStream">Stream containing the font bytes.</param>
    static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
    {
        // Read the entire font stream into a byte array
        byte[] fontData = new byte[fontStream.Length];
        fontStream.Position = 0;
        fontStream.Read(fontData, 0, fontData.Length);

        // Allocate unmanaged memory and copy the font data there
        IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
        try
        {
            Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
            // Add the font from memory to the private collection
            privateCollection.AddMemoryFont(dataPointer, fontData.Length);
        }
        finally
        {
            // Free the unmanaged memory to avoid leaks
            Marshal.FreeHGlobal(dataPointer);
        }
    }
}