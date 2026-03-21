# Structure Comparison: MedSuites2.0_2023 vs GeneratedWebApp

## Side-by-Side Comparison

### MedSuites2.0_2023 (Source)
```
MedSuites2.0_2023/
├── MedSuitesApps/ (Main Web Project)
│   ├── Personnel/
│   │   ├── CallSchedule.aspx
│   │   ├── ClassType.aspx
│   │   └── Login.aspx
│   ├── Evaluation/
│   ├── Management/
│   ├── Registration/
│   ├── DashboardUserControls/
│   ├── App_Code/
│   ├── App_Data/
│   ├── css/
│   ├── js/
│   ├── Images/
│   ├── Dashboard5.aspx
│   └── Web.config
│
├── MedSuitesLib/ (Class Library)
├── PrimaryCore2008/ (Class Library)
├── PrimaryPageControls2008/ (Class Library)
├── PrimarySecurity/ (Class Library)
└── GSACaughtException/ (Class Library)
```

### GeneratedWebApp (Target for codeG)
```
GeneratedWebApp/
├── Pages/
│   ├── Personnel/          ← Maps to MedSuitesApps/Personnel/
│   ├── Evaluation/         ← Maps to MedSuitesApps/Evaluation/
│   ├── Management/         ← Maps to MedSuitesApps/Management/
│   └── Registration/       ← Maps to MedSuitesApps/Registration/
│
├── UserControls/           ← Maps to DashboardUserControls/
├── Admin/                  ← Maps to Admin/
├── MasterPages/            ← Master pages
├── App_Code/               ← Shared code
├── App_Data/               ← Database files
├── css/                    ← Stylesheets
├── js/                     ← JavaScript
├── Images/                 ← Images
│
├── PrimaryCore2008/        ← Class library (copied from MedSuites)
├── PrimaryPageControls2008/← Class library (copied from MedSuites)
├── PrimarySecurity/        ← Class library (copied from MedSuites)
├── GSACaughtException/     ← Class library (copied from MedSuites)
│
├── Default.aspx           ← Dashboard equivalent
└── Web.config
```

---

## Key Differences

| Aspect | MedSuites2.0_2023 | GeneratedWebApp |
|--------|-------------------|-----------------|
| **Type** | Solution with multiple projects | Single web application project |
| **Features at Root** | Yes (Personnel/, Evaluation/) | No (under Pages/) |
| **User Controls** | DashboardUserControls/ | UserControls/ |
| **Class Libraries** | Separate projects | Can add as App_Code/ |
| **Dashboard** | Dashboard5.aspx | Default.aspx |

---

## Mapping Guide for codeG

When generating code for GeneratedWebApp based on MedSuites patterns:

### Feature Pages
**MedSuites**: `MedSuitesApps/Personnel/CallSchedule.aspx`  
**Target**: `Pages/Personnel/CallSchedule.aspx`

### User Controls  
**MedSuites**: `MedSuitesApps/DashboardUserControls/SomeControl.ascx`  
**Target**: `UserControls/SomeControl.ascx`

### Shared Code
**MedSuites**: `MedSuitesLib/SomeClass.cs` (separate project)  
**Target**: `App_Code/SomeClass.cs`

### Resources
**MedSuites**: `MedSuitesApps/css/main.css`  
**Target**: `css/main.css`

---

## Recommended Workflow

1. **Analyze MedSuites feature** you want to replicate
2. **Determine target location** in GeneratedWebApp
3. **Run codeG.exe** with appropriate parameters
4. **Verify structure** matches the mapping above

### Example: Replicating Personnel Module

```powershell
# From MedSuites:
# MedSuitesApps/Personnel/CallSchedule.aspx

# Generate in GeneratedWebApp:
codeG.exe generate `
  --feature Personnel `
  --page CallSchedule `
  --output "Pages\Personnel"
  
# Result:
# Pages/Personnel/CallSchedule.aspx ✓
# Pages/Personnel/CallSchedule.aspx.cs ✓
# Pages/Personnel/CallSchedule.aspx.designer.cs ✓
```

---

## Future Enhancements

To fully match MedSuites2.0_2023:

1. **Add Class Library Projects**:
   - GeneratedWebAppLib (like MedSuitesLib)
   - GeneratedSecurity (like PrimarySecurity)
   - GeneratedCore (like PrimaryCore2008)

2. **Update Solution Structure**:
   ```
   GeneratedWebApp.sln
   ├── GeneratedWebApp (Web)
   ├── GeneratedWebAppLib (Class Library)
   ├── GeneratedSecurity (Class Library)
   └── GeneratedCore (Class Library)
   ```

3. **Add Web.config Sections** from MedSuites for:
   - Authentication
   - Connection strings
   - Custom settings

---

## Notes

- ✅ Current structure is simplified for codeG initial use
- ✅ Maintains feature-based organization
- ✅ Easy to extend with additional projects
- ✅ Compatible with MedSuites patterns
