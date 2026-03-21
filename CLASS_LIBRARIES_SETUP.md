# Class Library Projects - Installation Guide

## ✅ Projects Copied from MedSuites2.0_2023

The following 4 class library projects have been copied to your GeneratedWebApp directory:

1. **PrimaryCore2008** - Core business logic library
   - GUID: `{08F9CD44-8D94-4062-B3A4-FFD919FEB44A}`
   - Path: `PrimaryCore2008\PrimaryCore2008.csproj`

2. **PrimaryPageControls2008** - Custom ASP.NET controls library
   - GUID: `{C50FA156-4A32-465C-B648-EC5763997838}`
   - Path: `PrimaryPageControls2008\PrimaryPageControls2008.csproj`

3. **PrimarySecurity** - Security and authentication library
   - GUID: `{5304D3EC-E0D9-40A5-9336-0E673E9F4CCC}`
   - Path: `PrimarySecurity\PrimarySecurity.csproj`

4. **GSACaughtException** - Exception handling library
   - GUID: `{D1ACA557-70F1-4B0C-BCEA-9AB765BFC0B1}`
   - Path: `GSACaughtException\GSACaughtException.csproj`

---

## 📋 How to Add to Solution (Visual Studio)

### Method 1: Using Visual Studio (Recommended)

1. **Close the solution** in Visual Studio if it's open

2. **Right-click on the solution** in Solution Explorer
   
3. Select **Add → Existing Project...**

4. **Navigate and add each project**:
   - Browse to `PrimaryCore2008\PrimaryCore2008.csproj` → Click OK
   - Browse to `PrimaryPageControls2008\PrimaryPageControls2008.csproj` → Click OK
   - Browse to `PrimarySecurity\PrimarySecurity.csproj` → Click OK
   - Browse to `GSACaughtException\GSACaughtException.csproj` → Click OK

5. **Save the solution**

### Method 2: Manually Edit Solution File

If Visual Studio is closed, you can manually edit `GeneratedWebApp.sln`:

1. **Close Visual Studio**

2. **Open `GeneratedWebApp.sln`** in a text editor

3. **Add these lines** after the existing `Project` line and before `Global`:

```
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "PrimaryCore2008", "PrimaryCore2008\PrimaryCore2008.csproj", "{08F9CD44-8D94-4062-B3A4-FFD919FEB44A}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "PrimaryPageControls2008", "PrimaryPageControls2008\PrimaryPageControls2008.csproj", "{C50FA156-4A32-465C-B648-EC5763997838}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "PrimarySecurity", "PrimarySecurity\PrimarySecurity.csproj", "{5304D3EC-E0D9-40A5-9336-0E673E9F4CCC}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "GSACaughtException", "GSACaughtException\GSACaughtException.csproj", "{D1ACA557-70F1-4B0C-BCEA-9AB765BFC0B1}"
EndProject
```

4. **Add build configurations** in the `GlobalSection(ProjectConfigurationPlatforms)` section:

```
{08F9CD44-8D94-4062-B3A4-FFD919FEB44A}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
{08F9CD44-8D94-4062-B3A4-FFD919FEB44A}.Debug|Any CPU.Build.0 = Debug|Any CPU
{08F9CD44-8D94-4062-B3A4-FFD919FEB44A}.Release|Any CPU.ActiveCfg = Release|Any CPU
{08F9CD44-8D94-4062-B3A4-FFD919FEB44A}.Release|Any CPU.Build.0 = Release|Any CPU
{C50FA156-4A32-465C-B648-EC5763997838}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
{C50FA156-4A32-465C-B648-EC5763997838}.Debug|Any CPU.Build.0 = Debug|Any CPU
{C50FA156-4A32-465C-B648-EC5763997838}.Release|Any CPU.ActiveCfg = Release|Any CPU
{C50FA156-4A32-465C-B648-EC5763997838}.Release|Any CPU.Build.0 = Release|Any CPU
{5304D3EC-E0D9-40A5-9336-0E673E9F4CCC}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
{5304D3EC-E0D9-40A5-9336-0E673E9F4CCC}.Debug|Any CPU.Build.0 = Debug|Any CPU
{5304D3EC-E0D9-40A5-9336-0E673E9F4CCC}.Release|Any CPU.ActiveCfg = Release|Any CPU
{5304D3EC-E0D9-40A5-9336-0E673E9F4CCC}.Release|Any CPU.Build.0 = Release|Any CPU
{D1ACA557-70F1-4B0C-BCEA-9AB765BFC0B1}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
{D1ACA557-70F1-4B0C-BCEA-9AB765BFC0B1}.Debug|Any CPU.Build.0 = Debug|Any CPU
{D1ACA557-70F1-4B0C-BCEA-9AB765BFC0B1}.Release|Any CPU.ActiveCfg = Release|Any CPU
{D1ACA557-70F1-4B0C-BCEA-9AB765BFC0B1}.Release|Any CPU.Build.0 = Release|Any CPU
```

5. **Save and reopen** in Visual Studio

---

## 🔗 Add Project References to GeneratedWebApp

After adding the projects to the solution, add references from GeneratedWebApp to these libraries:

1. **Right-click on GeneratedWebApp project** → **Add → Reference...**

2. **Select "Projects"** tab

3. **Check all 4 projects**:
   - ☑ GSACaughtException
   - ☑ PrimaryCore2008
   - ☑ PrimaryPageControls2008
   - ☑ PrimarySecurity

4. **Click OK**

---

## 📁 Updated Directory Structure

```
GeneratedWebApp/
├── Admin/
├── App_Code/
├── App_Data/
├── css/
├── Images/
├── js/
├── MasterPages/
├── Pages/
├── Properties/
├── UserControls/
├── GSACaughtException/         ← Class library (exception handling)
├── PrimaryCore2008/            ← Class library (core logic)
├── PrimaryPageControls2008/    ← Class library (custom controls)
├── PrimarySecurity/            ← Class library (security)
├── Default.aspx
├── Web.config
├── GeneratedWebApp.csproj
└── GeneratedWebApp.sln
```

---

## ⚙️ Build Configuration

After adding all projects:

1. **Set GeneratedWebApp as StartUp Project**:
   - Right-click GeneratedWebApp → Set as StartUp Project

2. **Build the solution**:
   - Press `Ctrl+Shift+B` or Build → Build Solution

3. **Verify all projects build successfully**

---

## 🎯 Using the Libraries

### In Your ASP.NET Pages

```csharp
using PrimaryCore2008;
using PrimaryPageControls2008;
using PrimarySecurity;
using GSACaughtException;

namespace GeneratedWebApp.Pages.Personnel
{
    public partial class CallSchedule : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Use classes from the libraries
        }
    }
}
```

---

## 📝 Notes

- These projects maintain their original namespaces from MedSuites2.0_2023
- The bin/obj folders have been copied but will be regenerated on build
- Dependencies between these projects are preserved
- Configuration files (app.config) are included if they existed

---

## ✅ Next Steps

1. Add the projects to the solution using Method 1 or 2 above
2. Add project references from GeneratedWebApp to these libraries
3. Build the entire solution
4. Start using the library classes in your generated pages
5. Commit the changes to Git

---

## 🔄 Git Integration

These projects should be committed to your repository. Update `.gitignore` if needed to exclude:
- `/PrimaryCore2008/bin/`
- `/PrimaryCore2008/obj/`
- (Same for other projects)

The .gitignore already handles these patterns globally.
