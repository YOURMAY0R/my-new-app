# WPF Boilerplate Template

[![.NET](https://img.shields.io/badge/.NET-9.0-blue?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

**A reusable WPF MVVM boilerplate template for internal projects**

Create new WPF projects with standardized folder structure, MVVM-ready architecture, and automatic renaming of solution, project, and namespaces.

---

## Table of Contents

1. [Overview](#overview)
2. [Requirements](#requirements)
3. [Installation](#installation)
4. [Generating a New Project](#generating-a-new-project)
5. [Renaming and SourceName](#renaming-and-sourcename)
6. [Updating the Template](#updating-the-template)
7. [File Structure](#file-structure)
8. [First Run Example](#first-run-example)

---

## Overview

This template provides:

- MVVM-ready WPF project structure
- Pre-configured solution and project files
- Automatic renaming of solution, project, and namespaces
- Modular folders for Views, ViewModels, Models, and Services

It allows your team to standardize WPF project architecture and reduce setup time for new projects.

---

## Requirements

- **.NET SDK 9.0** or higher
- **Git**
- **Visual Studio 2022** or later (recommended)

---

## Installation

### Step 1: Clone the template repository
```bash
git clone https://github.com/mokong2025/wpf-boilerplate.git
cd wpf-boilerplate
```

### Step 2: Install the template locally
```bash
dotnet new install .
```

You should see:
```
The following template packages will be installed:
   wpf-boilerplate

Success: WPF Boilerplate installed
```

⚠ **Important**: Make sure `.template.config/template.json` exists and is named correctly (not `.txt`).

---

## Generating a New Project

After installation, create a new project anywhere:
```bash
cd ~/source/repos  # folder where you want the new project
dotnet new mynewapp -n MyNewApp
```

This will generate:
```
MyNewApp/
├── MyNewApp.sln
├── MyNewApp/
│   ├── MyNewApp.csproj
│   └── ...
```

Everything — solution name, project name, namespaces, and assembly name — is automatically renamed.

---

## Renaming and SourceName

The automatic renaming works because `template.json` contains:
```json
"sourceName": "MyNewApp"
```

- This must **exactly match** your project and solution name
- **Case-sensitive**
- Do not rename the template repository itself

The template acts as a generator, and each new project is independent.

---

## Updating the Template

If the template changes (new features, folder structure, etc.), run:
```bash
dotnet new uninstall mynewapp
cd wpf-boilerplate
dotnet new install .
```

## File Structure

```
MyNewApp/
├── MyNewApp.sln
├── MyNewApp/
│   ├── Models/
│   ├── ViewModels/
│   ├── Views/
│   ├── Services/
│   ├── App.xaml
│   ├── App.xaml.cs
│   └── MyNewApp.csproj
```

---

## First Run Example

Open terminal:
```bash
cd ~/source/repos
dotnet new mynewapp -n MyNewApp

rm -rf .git
git init  # to reinitialize git
git add .
git commit -m "Initial commit from WPF boilerplate template"
```

Add the remote:
```bash
git remote add origin https://github.com/yourusername/my-new-app.git
git branch -M main
```

Push the project:
```bash
git push -u origin main
```

Open the generated solution in Visual Studio:
```
~/source/repos/MyNewApp/MyNewApp.sln
```

Build and run — everything is ready with MVVM folders pre-configured.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.