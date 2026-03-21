# GeneratedWebApp - Project Structure Guide

This project mirrors the MedSuites2.0_2023 structure for codeG.exe generated pages.

## Directory Structure

```
GeneratedWebApp/
├── Admin/                      # Administrative pages
├── App_Code/                   # Shared code files
├── App_Data/                   # Database files
├── css/                        # Stylesheets
├── js/                         # JavaScript files
├── Images/                     # Image assets
├── UserControls/               # ASCX user controls
├── Pages/                      # Feature-specific pages
├── MasterPages/                # Master pages
├── Properties/                 # Assembly info
├── Default.aspx               # Home page
└── Web.config                 # Configuration
```

## How to Use with codeG.exe

### Generated Pages Placement
When codeG.exe generates pages, place them in appropriate directories:

1. **Feature Pages** → `Pages/[FeatureName]/`
   - Example: `Pages/Personnel/`, `Pages/Evaluation/`

2. **User Controls** → `UserControls/`
   - Example: `UserControls/DatePicker.ascx`

3. **Admin Pages** → `Admin/`
   - Example: `Admin/UserManagement.aspx`

4. **Stylesheets** → `css/`
5. **Scripts** → `js/`
6. **Images** → `Images/`

### codeG.exe Workflow

1. Run `codeG.exe` to generate your ASP.NET pages
2. Generated files will include:
   - `.aspx` page files
   - `.aspx.cs` code-behind files
   - `.aspx.designer.cs` designer files
   - Optional `.ascx` user controls

3. Place generated files in the appropriate directory
4. Build and run the project in Visual Studio

## Target Framework
- .NET Framework 4.8
- ASP.NET Web Forms

## Based On
MedSuites2.0_2023 project structure
