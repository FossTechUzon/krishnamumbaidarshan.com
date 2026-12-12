# About Us Section — Investigation Report

## Summary Answer

The About Us section on the home page has **two images** and **seven distinct overlay/decorative texts**:

| Element | Current State |
|---|---|
| **Main (large) image** | Dynamic — reads `Model.AboutUs.Image` from the `AboutUs` DB table |
| **Small (polaroid) image** | **Hardcoded** — always `/images/about-polaroid-cst.png`; no DB field exists for it |
| `"Iconic Places"` pill text | **Hardcoded** in `about-floating-pill` div |
| `"Unforgettable Experiences"` pill sub-text | **Hardcoded** in `about-floating-pill` div |
| `"Discover / Mumbai"` label on main image | **Hardcoded** in `about-discover-label` div |
| `"Same City / Different Stories"` caption on polaroid | **Hardcoded** in `about-polaroid-caption` div |
| `"Travel / Explore / Repeat"` doodle words | **Hardcoded** in `about-travel-words` div (decorative only) |
| `"Explore Mumbai with us and create memories…"` closing quote | **Hardcoded** in `about-closing-quote` div (not falling back to any model field) |
| Left content: Title | Dynamic — `Model.AboutUs.Title` |
| Left content: Description | Dynamic — `Model.AboutUs.Description` (HTML via TinyMCE) |

The `AboutUs` model has **no field** for the small/polaroid image. It also has no fields for any of the overlay texts.

---

## Evidence

### 1. `AboutUs` Model — `Models/AboutUs.cs`

```csharp
public class AboutUs : ITimeStampedModel
{
    public int AboutUsId { get; set; }
    public string Title { get; set; }        // ✅ Dynamic (used in view)
    public string Description { get; set; }  // ✅ Dynamic (used in view)
    public string Keywords { get; set; }
    public string Image { get; set; }        // ✅ Dynamic — MAIN image only
    public string Video { get; set; }
    public string Slug { get; set; }
    public string WhyUs { get; set; }
    public string Vision { get; set; }
    public string Mission { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastModified { get; set; }
}
```

**Missing fields needed:** `SmallImage` (polaroid card), `DiscoverLabel`, `PillTitle`, `PillSubTitle`, `PolaroidCaption`, `ClosingQuote`.

---

### 2. Home View — `Views/Home/Index.cshtml`, lines 979–1065

#### Main image (line 1043) — DYNAMIC ✅
```html
<img src="@(!string.IsNullOrWhiteSpace(Model.AboutUs?.Image) 
    ? Model.AboutUs.Image 
    : "/images/about-main-bus.png")" ... class="about-main-img" />
```
Falls back to `/images/about-main-bus.png` when no DB value.

#### `about-discover-label` (lines 1044–1047) — HARDCODED ❌
```html
<div class="about-discover-label">
    Discover<br />Mumbai
</div>
```

#### `about-floating-pill` (lines 1047–1055) — HARDCODED ❌
```html
<div class="pill-title">Iconic Places</div>
<div class="pill-sub">Unforgettable Experiences</div>
```

#### Small/polaroid image (line 1058) — HARDCODED ❌
```html
<img src="/images/about-polaroid-cst.png" ... class="about-polaroid-img" />
```
No model field involved. Static path only.

#### `about-polaroid-caption` (lines 1059–1062) — HARDCODED ❌
```html
<div class="about-polaroid-caption">
    Same City<br />Different Stories
</div>
```

#### `about-travel-words` doodle (lines 1031–1036) — HARDCODED ❌ (decorative)
```html
<span>Travel</span>
<span>Explore</span>
<span>Repeat</span>
```
These are purely decorative floating words; making them dynamic is optional.

#### `about-closing-quote` (lines 1018–1023) — HARDCODED ❌
```html
<div class="about-closing-quote">
    Explore Mumbai with us and<br />
    create memories that last a lifetime!
</div>
```
No model field fallback; always rendered verbatim.

---

### 3. Admin Controller — `Areas/FossTech/Controllers/AboutUsController.cs`

- `Create` action accepts `IFormFile formImage` — uploads to `/img/Abouts/`. ✅
- `Edit` action accepts `IFormFile image` — uploads to `/img/Abouts/`. ✅
- Both actions use `Guid.NewGuid() + extension` for file naming.
- **Edit does NOT save `WhyUs`** — the property is set in the form but the edit POST only assigns:  
  `Title`, `Description`, `Keywords`, `Slug`, `SortOrder`, `Video`, `Vision`, `Mission` — `WhyUs` is silently dropped.
- No field for a second image (`SmallImage`) exists anywhere in the controller or model.

---

### 4. Admin Edit View — `Areas/FossTech/Views/AboutUs/Edit.cshtml`

Fields exposed in the Edit form:
- Title ✅
- Description (TinyMCE rich text) ✅  
- Keywords ✅  
- Image (file upload → main image) ✅  
- Mission ✅  
- Vision ✅  
- WhyUs ✅ (but NOT saved — bug in POST action)  
- Video ✅  
- SortOrder ✅  

**Not present:** any field for a second/small image, or any of the overlay text fields.

---

### 5. DbContext — `Data/ApplicationDbContext.cs`, line 23

```csharp
public DbSet<AboutUs> AboutUs { get; set; }
```

Standard EF Core registration. No Fluent API configuration seen in the first 40 lines; no composite keys or unusual constraints.

---

### 6. Hero Banner — lines 23–50

The hero banner is fully dynamic and working correctly:
- Rendered only when `Model.WebSetting.Slider == true`.
- Loops `Model.SliderImages` from `_context.SliderImages.OrderBy(x => x.Order)`.
- Each slide uses `item.Image`, `item.OnImageTitle`, `item.OnImageSubtitle` — all dynamic from the DB.
- **No issue with the hero banner.** The first user message ("hero banner dashboard se dynamic nhi hai") appears to refer to the About Us section images/texts, not the hero slider itself — the slider is already fully wired to the DB.

---

## Conclusions

### What needs to be added to the `AboutUs` model

| New Property | Purpose | Maps to view element |
|---|---|---|
| `SmallImage` (string) | File path for the polaroid/small card image | Line 1058 `<img src="/images/about-polaroid-cst.png">` |
| `PillTitle` (string) | "Iconic Places" label on floating pill | Line 1050 |
| `PillSubTitle` (string) | "Unforgettable Experiences" sub-label | Line 1051 |
| `PolaroidCaption` (string) | "Same City Different Stories" caption | Lines 1060–1061 |
| `DiscoverLabel` (string) | "Discover Mumbai" label on main image | Lines 1045–1046 |
| `ClosingQuote` (string) | "Explore Mumbai with us…" tagline | Lines 1019–1021 |

`Travel / Explore / Repeat` is a purely decorative CSS doodle; making it dynamic is optional and lower priority.

### Changes required (not implemented here)

1. **Model** (`Models/AboutUs.cs`): Add six new string properties listed above.
2. **Migration**: Add a new EF Core migration to extend the `AboutUs` table with six new nullable varchar columns.
3. **Admin Edit view** (`Areas/FossTech/Views/AboutUs/Edit.cshtml`):  
   a. Add a file upload field (`name="smallImage"`) for the small image, with a preview of the current value.  
   b. Add text inputs for `PillTitle`, `PillSubTitle`, `PolaroidCaption`, `DiscoverLabel`, `ClosingQuote`.
4. **Admin Create view** (`Areas/FossTech/Views/AboutUs/Create.cshtml`): Same new fields.
5. **Admin Controller Edit POST** (`Areas/FossTech/Controllers/AboutUsController.cs`):  
   a. Accept `IFormFile smallImage` parameter.  
   b. Upload it to `/img/Abouts/` the same way `image` is handled; store path in `thisPost.SmallImage`.  
   c. Assign the five new text fields from `post`.  
   d. **Also fix the existing `WhyUs` drop bug** — add `thisPost.WhyUs = post.WhyUs;` to the Edit POST.
6. **Admin Controller Create POST**: Same — accept `IFormFile formSmallImage`, upload and store in `aboutUs.SmallImage`.
7. **Home view** (`Views/Home/Index.cshtml`, lines 1044–1062):  
   Replace hardcoded strings with model-driven fallbacks:
   ```
   about-discover-label   → Model.AboutUs.DiscoverLabel   ?? "Discover\nMumbai"
   pill-title             → Model.AboutUs.PillTitle        ?? "Iconic Places"
   pill-sub               → Model.AboutUs.PillSubTitle     ?? "Unforgettable Experiences"
   about-polaroid-card img → Model.AboutUs.SmallImage      ?? "/images/about-polaroid-cst.png"
   about-polaroid-caption  → Model.AboutUs.PolaroidCaption ?? "Same City\nDifferent Stories"
   about-closing-quote    → Model.AboutUs.ClosingQuote     ?? "Explore Mumbai with us and\ncreate memories that last a lifetime!"
   ```
