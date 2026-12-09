---
name: patch-codes
description: C# examples for Patch Codes using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Patch Codes

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Patch Codes** category.
This folder contains standalone C# examples for Patch Codes operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [generate-patch-i-barcode-as-separate-png-image-using-default-patchonly-mode-and-save-to-file.cs](./generate-patch-i-barcode-as-separate-png-image-using-default-patchonly-mode-and-save-to-file.cs) | `BarcodeGenerator` | Generate a Patch I barcode as separate PNG image using default PatchOnly mode and save to ... |
| [generate-patch-i-barcode-on-a4-portrait-page-with-borders-and-save-as-patchi-a4-portraitpng.cs](./generate-patch-i-barcode-on-a4-portrait-page-with-borders-and-save-as-patchi-a4-portraitpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate Patch I barcode on an A4 portrait page with borders and save as PatchI_A4_Portrai... |
| [generate-patch-i-barcode-on-a4-portrait-page-with-hidden-code-text-then-save.cs](./generate-patch-i-barcode-on-a4-portrait-page-with-hidden-code-text-then-save.cs) | `BarcodeGenerator` | Generate Patch I barcode on an A4 portrait page with hidden code text, then save. |
| [generate-patch-i-barcode-on-a4-portrait-page-with-qr-payload-qr-a4-hide-code-text-then-save.cs](./generate-patch-i-barcode-on-a4-portrait-page-with-qr-payload-qr-a4-hide-code-text-then-save.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch I barcode on an A4 portrait page with QR payload QR_A4, hide code text, the... |
| [generate-patch-i-barcode-on-a4-portrait-png-page-with-qr-payload-qr-separate-hide-code-text-then-save-use-patchformata4.cs](./generate-patch-i-barcode-on-a4-portrait-png-page-with-qr-payload-qr-separate-hide-code-text-then-save-use-patchformata4.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch I barcode on an A4 portrait PNG page with QR payload QR_Separate, hide code... |
| [generate-patch-i-barcode-on-us-letter-portrait-page-with-32pixel-font-and-qr-payload-qr-i-then-save-set-fontmodemanual-a.cs](./generate-patch-i-barcode-on-us-letter-portrait-page-with-32pixel-font-and-qr-payload-qr-i-then-save-set-fontmodemanual-a.cs) | `QrParameters`, `FontUnit`, `BarcodeGenerator` | Generate Patch I barcode on a US Letter portrait page with 32-pixel font and QR payload QR... |
| [generate-patch-ii-barcode-on-a4-landscape-page-with-borders-and-save-as-patchii-a4-landscapepng.cs](./generate-patch-ii-barcode-on-a4-landscape-page-with-borders-and-save-as-patchii-a4-landscapepng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate Patch II barcode on an A4 landscape page with borders and save as PatchII_A4_Land... |
| [generate-patch-ii-barcode-on-a4-landscape-page-with-custom-font-size-20-pixels-then-save-set-fontmodemanual-and-visible.cs](./generate-patch-ii-barcode-on-a4-landscape-page-with-custom-font-size-20-pixels-then-save-set-fontmodemanual-and-visible.cs) | `FontUnit`, `BarcodeGenerator` | Generate Patch II barcode on an A4 landscape page with custom font size 20 pixels, then sa... |
| [generate-patch-ii-barcode-on-a4-portrait-png-page-with-hidden-code-text-and-qr-payload-qr2-then-save-use-patchformata4-a.cs](./generate-patch-ii-barcode-on-a4-portrait-png-page-with-hidden-code-text-and-qr-payload-qr2-then-save-use-patchformata4-a.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch II barcode on an A4 portrait PNG page with hidden code text and QR payload ... |
| [generate-patch-ii-barcode-on-us-letter-landscape-page-with-qr-payload-qrlink-and-hidden-code-text-then-save.cs](./generate-patch-ii-barcode-on-us-letter-landscape-page-with-qr-payload-qrlink-and-hidden-code-text-then-save.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch II barcode on a US Letter landscape page with QR payload QRLink and hidden ... |
| [generate-patch-iii-barcode-as-separate-png-image-while-hiding-code-text-saving-as-patchiii-hiddenpng.cs](./generate-patch-iii-barcode-as-separate-png-image-while-hiding-code-text-saving-as-patchiii-hiddenpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate Patch III barcode as separate PNG image while hiding code text, saving as PatchII... |
| [generate-patch-iii-barcode-as-separate-png-image-with-custom-font-size-26-pixels-then-save-set-fontmodemanual-and-visibl.cs](./generate-patch-iii-barcode-as-separate-png-image-with-custom-font-size-26-pixels-then-save-set-fontmodemanual-and-visibl.cs) | `FontUnit`, `BarcodeGenerator` | Generate Patch III barcode as separate PNG image with custom font size 26 pixels, then sav... |
| [generate-patch-iii-barcode-on-a4-portrait-page-with-qr-payload-qr-iii-and-hide-code-text-then-save.cs](./generate-patch-iii-barcode-on-a4-portrait-page-with-qr-payload-qr-iii-and-hide-code-text-then-save.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch III barcode on an A4 portrait page with QR payload QR_III and hide code tex... |
| [generate-patch-iii-barcode-on-us-letter-portrait-page-with-borders-and-save-as-patchiii-usletter-portraitpng.cs](./generate-patch-iii-barcode-on-us-letter-portrait-page-with-borders-and-save-as-patchiii-usletter-portraitpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate Patch III barcode on a US Letter portrait page with borders and save as PatchIII_... |
| [generate-patch-iii-barcode-on-us-letter-portrait-page-with-hidden-code-text-then-save.cs](./generate-patch-iii-barcode-on-us-letter-portrait-page-with-hidden-code-text-then-save.cs) | `BarcodeGenerator` | Generate Patch III barcode on a US Letter portrait page with hidden code text , then save. |
| [generate-patch-iii-barcode-on-us-letter-portrait-page-with-qr-payload-qr-us-then-save.cs](./generate-patch-iii-barcode-on-us-letter-portrait-page-with-qr-payload-qr-us-then-save.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch III barcode on a US Letter portrait page with QR payload QR_US, then save. |
| [generate-patch-iv-barcode-on-a4-landscape-page-customize-font-size-to-18-pixels-and-save-set-fontmodemanual-and-visible.cs](./generate-patch-iv-barcode-on-a4-landscape-page-customize-font-size-to-18-pixels-and-save-set-fontmodemanual-and-visible.cs) | `FontUnit`, `BarcodeGenerator` | Generate Patch IV barcode on an A4 landscape page, customize font size to 18 pixels, and s... |
| [generate-patch-iv-barcode-on-a4-landscape-page-with-custom-font-size-16-pixels-then-save-set-fontmodemanual-and-visible.cs](./generate-patch-iv-barcode-on-a4-landscape-page-with-custom-font-size-16-pixels-then-save-set-fontmodemanual-and-visible.cs) | `FontUnit`, `BarcodeGenerator` | Generate Patch IV barcode on an A4 landscape page with custom font size 16 pixels, then sa... |
| [generate-patch-iv-barcode-on-a4-portrait-png-page-with-complementary-qr-code-containing-qrdata-and-save-use-patchformata.cs](./generate-patch-iv-barcode-on-a4-portrait-png-page-with-complementary-qr-code-containing-qrdata-and-save-use-patchformata.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch IV barcode on an A4 portrait PNG page with complementary QR code containing... |
| [generate-patch-iv-barcode-on-a4-portrait-png-page-with-hidden-code-text-qr-payload-qr-separate4-then-save-use-patchforma.cs](./generate-patch-iv-barcode-on-a4-portrait-png-page-with-hidden-code-text-qr-payload-qr-separate4-then-save-use-patchforma.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch IV barcode on an A4 portrait PNG page with hidden code text, QR payload QR_... |
| [generate-patch-iv-barcode-on-a4-portrait-png-page-with-qr-payload-qr4-and-default-font-then-save-use-patchformata4-and-e.cs](./generate-patch-iv-barcode-on-a4-portrait-png-page-with-qr-payload-qr4-and-default-font-then-save-use-patchformata4-and-e.cs) | `QrParameters`, `FontUnit`, `BarcodeGenerator` | Generate Patch IV barcode on an A4 portrait PNG page with QR payload QR4 and default font,... |
| [generate-patch-iv-barcode-on-us-letter-landscape-page-with-borders-and-save-as-patchiv-usletter-landscapepng.cs](./generate-patch-iv-barcode-on-us-letter-landscape-page-with-borders-and-save-as-patchiv-usletter-landscapepng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate Patch IV barcode on a US Letter landscape page with borders and save as PatchIV_U... |
| [generate-patch-iv-barcode-on-us-letter-landscape-page-with-hidden-code-text-then-save.cs](./generate-patch-iv-barcode-on-us-letter-landscape-page-with-hidden-code-text-then-save.cs) | `BarcodeGenerator` | Generate Patch IV barcode on a US Letter landscape page with hidden code text , then save. |
| [generate-patch-t-barcode-as-separate-png-image-with-custom-font-size-20-pixels-then-save-set-fontmodemanual-and-visible.cs](./generate-patch-t-barcode-as-separate-png-image-with-custom-font-size-20-pixels-then-save-set-fontmodemanual-and-visible.cs) | `FontUnit`, `BarcodeGenerator` | Generate Patch T barcode as separate PNG image with custom font size 20 pixels, then save.... |
| [generate-patch-t-barcode-as-separate-png-image-with-hidden-code-text-and-default-settings-then-save.cs](./generate-patch-t-barcode-as-separate-png-image-with-hidden-code-text-and-default-settings-then-save.cs) | `BarcodeGenerator` | Generate Patch T barcode as separate PNG image with hidden code text and default settings,... |
| [generate-patch-t-barcode-on-a4-portrait-page-include-complementary-qr-code-qrtext-and-save.cs](./generate-patch-t-barcode-on-a4-portrait-page-include-complementary-qr-code-qrtext-and-save.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch T barcode on an A4 portrait page, include complementary QR code QRText, and... |
| [generate-patch-t-barcode-on-a4-portrait-png-page-with-qr-payload-info123-and-hidden-code-text-then-save-use-patchformata.cs](./generate-patch-t-barcode-on-a4-portrait-png-page-with-qr-payload-info123-and-hidden-code-text-then-save-use-patchformata.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch T barcode on an A4 portrait PNG page with QR payload Info123 and hidden cod... |
| [generate-patch-t-barcode-on-us-letter-portrait-page-hide-code-text-and-save-as-patcht-usletter-portraitpng.cs](./generate-patch-t-barcode-on-us-letter-portrait-page-hide-code-text-and-save-as-patcht-usletter-portraitpng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate Patch T barcode on a US Letter portrait page, hide code text, and save as PatchT_... |
| [generate-patch-vi-barcode-as-separate-png-image-using-default-settings-and-save-to-patchvipng.cs](./generate-patch-vi-barcode-as-separate-png-image-using-default-settings-and-save-to-patchvipng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate Patch VI barcode as separate PNG image using default settings and save to PatchVI... |
| [generate-patch-vi-barcode-on-a4-landscape-page-hide-code-text-and-save-as-patchvi-a4-landscapepng.cs](./generate-patch-vi-barcode-on-a4-landscape-page-hide-code-text-and-save-as-patchvi-a4-landscapepng.cs) | `BarCodeImageFormat`, `BarcodeGenerator` | Generate Patch VI barcode on an A4 landscape page, hide code text, and save as PatchVI_A4_... |
| [generate-patch-vi-barcode-on-a4-landscape-page-with-hidden-code-text-and-qr-payload-qr-vi-then-save.cs](./generate-patch-vi-barcode-on-a4-landscape-page-with-hidden-code-text-and-qr-payload-qr-vi-then-save.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch VI barcode on an A4 landscape page with hidden code text and QR payload QR_... |
| [generate-patch-vi-barcode-on-us-letter-landscape-page-with-hidden-code-text-then-save.cs](./generate-patch-vi-barcode-on-us-letter-landscape-page-with-hidden-code-text-then-save.cs) | `BarcodeGenerator` | Generate Patch VI barcode on a US Letter landscape page with hidden code text , then save. |
| [generate-patch-vi-barcode-on-us-letter-landscape-page-with-qr-payload-dataqr-then-save.cs](./generate-patch-vi-barcode-on-us-letter-landscape-page-with-qr-payload-dataqr-then-save.cs) | `QrParameters`, `BarcodeGenerator` | Generate Patch VI barcode on a US Letter landscape page with QR payload DataQR, then save. |

## Category Statistics
- Total examples: 33
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `BarcodeGenerator`
- `BarCodeImageFormat`
- `QrParameters`
- `FontUnit`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 33
<!-- AUTOGENERATED:END -->
