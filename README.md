# SnapForge-Image-Editor

A lightweight Windows Forms image editing application built with C# and .NET Framework 4.7.2.

## Overview

FSEE provides a simple two-screen workflow: select an image from your file system, then edit it using a set of built-in tools. It is a desktop application targeting Windows.

## Features

- **Open images** – Supports JPG, JPEG, PNG, and BMP formats
- **Grayscale conversion** – Converts the image using the luminosity method (0.3R + 0.59G + 0.11B)
- **Color inversion** – Inverts all RGB channels of the image
- **Crop** – Click and drag to draw a selection rectangle, then crop to that region
- **Save** – Export the edited image as PNG, JPG, BMP, or GIF

## Tech Stack

- **Language:** C#
- **Framework:** .NET Framework 4.7.2
- **UI:** Windows Forms (WinForms)
- **IDE:** Visual Studio 2022

## Getting Started

1. Clone the repository
2. Open `FSEE.sln` in Visual Studio
3. Build and run the project (Debug or Release)

> **Note:** This application targets Windows only due to its reliance on Windows Forms.

## Project Structure

```
FSEE/
├── FSEE.sln              # Solution file
└── FSEE/
    ├── Program.cs        # Application entry point
    ├── Form1.cs          # Home screen – file picker
    ├── Form2.cs          # Editor screen – image tools
    ├── App.config
    └── Properties/       # Assembly info and resources
```
