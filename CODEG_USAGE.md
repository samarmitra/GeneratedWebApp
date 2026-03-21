# codeG.exe Usage Guide for GeneratedWebApp

## Overview
This guide shows how to use codeG.exe to generate pages for this project, following the MedSuites2.0_2023 structure.

---

## Directory Mapping

### 1. Feature-Based Pages
Place feature-specific pages in organized modules:

```
Pages/
├── Personnel/
│   ├── CallSchedule.aspx
│   ├── CallSchedule.aspx.cs
│   ├── CallSchedule.aspx.designer.cs
│   ├── ClassType.aspx
│   └── ... (more personnel pages)
│
├── Evaluation/
│   ├── EvaluationForm.aspx
│   ├── EvaluationResults.aspx
│   └── ... (more evaluation pages)
│
└── Management/
    ├── Dashboard.aspx
    ├── Reports.aspx
    └── ... (more management pages)
```

### 2. Shared User Controls
Centralized reusable controls:

```
UserControls/
├── DateOptionUserControl.ascx
├── DateOptionUserControl.ascx.cs
├── ErrorUserControl.ascx
├── FileUploader.ascx
└── ... (more user controls)
```

### 3. Administrative Pages
```
Admin/
├── UserManagement.aspx
├── SystemConfiguration.aspx
└── ... (administrative pages)
```

### 4. Static Resources
```
css/
├── main.css
├── forms.css
└── responsive.css

js/
├── common.js
├── validation.js
└── utilities.js

Images/
├── logo.png
├── icons/
└── backgrounds/
```

---

## codeG.exe Command Examples

### Generate a Personnel Page
```powershell
codeG.exe generate --type page --feature Personnel --name CallSchedule --output "Pages\Personnel"
```

### Generate a User Control
```powershell
codeG.exe generate --type control --name DatePicker --output "UserControls"
```

### Generate an Admin Page
```powershell
codeG.exe generate --type page --feature Admin --name UserManagement --output "Admin"
```

### Generate a Feature Module (Batch)
```powershell
codeG.exe generate --type module --feature Evaluation --pages "Form,Results,History" --output "Pages\Evaluation"
```

---

## File Naming Conventions

### ASPX Pages
- **Format**: `[FeatureName]/[PageName].aspx`
- **Example**: `Personnel/CallSchedule.aspx`
- **Required Files**:
  - `CallSchedule.aspx` (markup)
  - `CallSchedule.aspx.cs` (code-behind)
  - `CallSchedule.aspx.designer.cs` (designer - auto-generated)

### User Controls (ASCX)
- **Format**: `[ControlName].ascx`
- **Example**: `DateOptionUserControl.ascx`
- **Required Files**:
  - `DateOptionUserControl.ascx` (markup)
  - `DateOptionUserControl.ascx.cs` (code-behind)

### Master Pages
- **Format**: `[MasterName].master`
- **Example**: `Site.master`
- **Location**: `MasterPages/`

### Code Files
- **Format**: `[ClassName].cs`
- **Location**: `App_Code/`

---

## Integration with Visual Studio

After generating files:

1. **Add to Project**:
   ```powershell
   # Files are automatically detected by Visual Studio
   # Or manually: Right-click project → Add → Existing Item
   ```

2. **Build**:
   ```powershell
   # From Visual Studio: Ctrl+Shift+B
   # Or from PowerShell:
   msbuild GeneratedWebApp.csproj /t:Build
   ```

3. **Run**:
   ```powershell
   # Press F5 in Visual Studio
   # Or use IIS Express
   ```

---

## Project Configuration

See `codeg-config.json` for detailed configuration:
- Target directories
- Naming conventions  
- Default namespaces
- Required references

---

## Best Practices

1. **Organize by Feature**: Group related pages in feature folders
2. **Reuse Controls**: Create shared user controls for common UI elements
3. **Consistent Naming**: Follow the naming conventions
4. **Designer Files**: Always generate .designer.cs files for proper control binding
5. **Namespaces**: Use `GeneratedWebApp.[FeatureName]` namespace pattern

---

## Example: Complete Page Generation

```powershell
# 1. Generate the page files
codeG.exe generate --type page `
  --feature Personnel `
  --name EmployeeProfile `
  --namespace GeneratedWebApp.Personnel `
  --output "Pages\Personnel"

# Result:
# - Pages/Personnel/EmployeeProfile.aspx
# - Pages/Personnel/EmployeeProfile.aspx.cs
# - Pages/Personnel/EmployeeProfile.aspx.designer.cs

# 2. Add related user control
codeG.exe generate --type control `
  --name EmployeePhoto `
  --namespace GeneratedWebApp.UserControls `
  --output "UserControls"

# Result:
# - UserControls/EmployeePhoto.ascx
# - UserControls/EmployeePhoto.ascx.cs

# 3. Build and run
msbuild /t:Build
```

---

## MedSuites2.0_2023 Compatibility

This structure exactly mirrors MedSuites2.0_2023 for:
- ✅ Same folder organization
- ✅ Compatible file placement
- ✅ Consistent naming patterns
- ✅ Feature-based modular structure

---

## Support

For more information, see:
- `STRUCTURE.md` - Detailed structure documentation
- `codeg-config.json` - Configuration reference
- `README.md` - Project overview
