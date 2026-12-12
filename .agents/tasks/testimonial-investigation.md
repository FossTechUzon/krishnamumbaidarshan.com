# Testimonial Section Investigation Report

## Summary Answer

The testimonial section on the home page **is already substantially dynamic** — it reads from the database (`Testimonials` table) and loops through records. However, it has **three specific gaps** that make it feel incomplete:

1. **Rating stars are always hardcoded to 5 stars** — there is no `Rating` property on the `Testimonial` model, so every card renders five `fas fa-star` icons unconditionally.
2. **Designation field is missing** — the model has no `Designation` (e.g. "Verified Traveler", customer's city, tour name) property, so the view derives a fake label from `Slug` via string manipulation and even has the `<span class="testimonial-tour">@tourName</span>` commented out.
3. **SubTitle from WebSettings is not rendered on the home page** — `WebSetting.TestimonialSubTitle` is managed in the admin but the home page section only renders `TestimonialTitle`; the subtitle line is absent.

Everything else — the toggle (`WebSetting.Testimonial`), title (`WebSetting.TestimonialTitle`), image, name, review text, sort order, and owl-carousel loop — already works dynamically from the dashboard.

---

## Evidence

### 1. `HomeController.cs` — Testimonials are fetched and passed

**File:** `Controllers/HomeController.cs`, lines 62–65 and 259

```csharp
var testimonials = await _context.Testimonials
    .Take(6)
    .ToListAsync();
// ...
Testimonials = testimonials,
```

Data is fetched from `ApplicationDbContext.Testimonials` and placed in `HomeViewModel.Testimonials`. The fetch is **not sorted** (no `.OrderBy(x => x.Order)` call, unlike the admin list controller which does sort). This means home page order depends on database insertion order, not the `Order` field.

---

### 2. `Models/Testimonial.cs` — Model properties

**File:** `Models/Testimonial.cs`

| Property | Type | Notes |
|---|---|---|
| `Id` | `int` | PK |
| `Image` | `string` | Path to uploaded image (`/img/testimonial/...`) |
| `Name` | `string` | Required |
| `Slug` | `string` | Used as a hacky stand-in for tour/designation label |
| `Review` | `string` | Required — the review text |
| `Order` | `int` | Sort order (but HomeController doesn't use it) |
| `CreatedAt` | `DateTime` | Timestamp |
| `LastModified` | `DateTime` | Timestamp |

**Missing:** `Designation` (shown as "Verified Traveler" hardcoded in `Views/Testimonials/Index.cshtml` line ~213), `Rating` (hardcoded 5 stars in both home and testimonials list page).

The DB snapshot at `Migrations/ApplicationDbContextModelSnapshot.cs` lines 2771–2805 confirms these exact columns exist in the `Testimonials` table — no extra columns.

---

### 3. `Data/ApplicationDbContext.cs` — DbSet confirmed

**File:** `Data/ApplicationDbContext.cs`, line 83

```csharp
public DbSet<Testimonial> Testimonials { get; set; }
```

✅ DbSet exists.

---

### 4. `Areas/FossTech/Controllers/TestimonialsController.cs` — Full admin CRUD exists

**File:** `Areas/FossTech/Controllers/TestimonialsController.cs`

Full CRUD: Index, Create, Edit, Delete, Details — all implemented and working. Image upload saves to `wwwroot/img/testimonial/`. Edit action maps: `Name`, `Review`, `Order`, `Slug` — no `Designation` or `Rating`.

The admin controller is registered in the navigation at:
`Areas/FossTech/Views/Shared/_Navigation.cshtml` line 46 — linked under the sidebar.

---

### 5. `Areas/FossTech/Views/Testimonials/` — Admin CRUD views exist

All four views exist and are functional:
- `Index.cshtml` — table with Image, Name, Review, Order + Edit/Details/Delete links
- `Create.cshtml` — form for Image (required file), Name, Slug, Review, Order
- `Edit.cshtml` — same form fields as Create
- `Details.cshtml` and `Delete.cshtml` — standard scaffold

**Gap:** No `Designation` or `Rating` input fields in Create/Edit forms.

---

### 6. `ViewModels/HomeViewModel.cs` — Testimonials included

**File:** `ViewModels/HomeViewModel.cs`, line 31

```csharp
public List<Testimonial> Testimonials { get; set; }
```

✅ Already part of the view model.

---

### 7. `Models/WebSetting.cs` — Section toggle + title + subtitle all exist

**File:** `Models/WebSetting.cs`, lines 129–134

```csharp
[DisplayName("Our Testimonials")]
public bool Testimonial { get; set; } = true;

[DisplayName("Our Testimonials Title")]
public string TestimonialTitle { get; set; } = "Our Testimonials Title";

[DisplayName("Our Testimonials SubTitle")]
public string TestimonialSubTitle { get; set; } = "Our Testimonials SubTitle";
```

All three are managed in `Areas/FossTech/Views/WebSettings/Index.cshtml` (lines 257–271).

---

### 8. `Views/Home/Index.cshtml` — Testimonial section (lines ~5848–5905)

The section is wrapped in:
```cshtml
@if (Model.WebSetting.Testimonial)
{
    @if (Model.Testimonials.Any())
    {
        <section id="testimonials">
```

**What is dynamic:**
- Section visibility: `Model.WebSetting.Testimonial` ✅
- Section heading: `Model.WebSetting.TestimonialTitle` ✅
- Card image: `item.Image` ✅
- Reviewer name: `item.Name` ✅
- Review text: `item.Review` ✅
- Number of cards shown: `.Take(6)` from DB ✅

**What is hardcoded:**
- **Rating stars**: Always 5 × `<i class="fas fa-star"></i>` — no `item.Rating` used
- **"Excellent" label**: Hardcoded text `<span class="rating-label">Excellent</span>`
- **Designation/caption**: The `<span class="testimonial-tour">@tourName</span>` is commented out; `tourName` was derived by reformatting `item.Slug`
- **SubTitle**: `Model.WebSetting.TestimonialSubTitle` exists but is not rendered in this section
- **Sort order**: `.Take(6)` with no `.OrderBy(x => x.Order)` — insertion order, not `Order` field

---

### 9. One complete testimonial card HTML (from `Index.cshtml` lines 5862–5894)

```html
<div>
    <div class="card">
        <img class="card-img-top" src="@item.Image" alt="@item.Name">

        <div class="testimonial-rating">
            <span class="rating-label">Excellent</span>       <!-- HARDCODED -->
            <div class="rating-stars">
                <i class="fas fa-star"></i>                   <!-- HARDCODED x5 -->
                <i class="fas fa-star"></i>
                <i class="fas fa-star"></i>
                <i class="fas fa-star"></i>
                <i class="fas fa-star"></i>
            </div>
        </div>

        <div class="card-body p-0">
            <div class="testimonial-header text-center">
                <h4 class="testimonial-name">@item.Name</h4>
                <!-- <span class="testimonial-tour">@tourName</span> -->  <!-- COMMENTED OUT -->
            </div>
            <p class="testimonial-review">
                " @item.Review "
            </p>
        </div>
    </div>
</div>
```

---

## Conclusions and Recommendations

### What already works (no changes needed)
- DB table, model, DbSet, admin CRUD controller, admin views — all complete
- HomeController fetches and passes testimonials
- HomeViewModel carries the list
- WebSetting toggle and title manage section visibility and heading
- Admin nav sidebar links to Testimonials management

### What needs to be fixed / added

#### Fix 1 — Add `Designation` and `Rating` to the `Testimonial` model
Add two properties to `Models/Testimonial.cs`:
```csharp
public string Designation { get; set; }  // e.g. "Verified Traveler", "Mumbai Tour Guest"
public int Rating { get; set; } = 5;    // 1–5 stars
```
Then create an EF Core migration to add these columns to the DB.

#### Fix 2 — Update admin Create/Edit views
Add `Designation` (text input) and `Rating` (number input 1–5) fields to:
- `Areas/FossTech/Views/Testimonials/Create.cshtml`
- `Areas/FossTech/Views/Testimonials/Edit.cshtml`

Update the `Edit` POST action in `Areas/FossTech/Controllers/TestimonialsController.cs` to also save `thisMember.Designation` and `thisMember.Rating`.

#### Fix 3 — Replace hardcoded stars and designation in home page view
In `Views/Home/Index.cshtml` testimonial loop:
- Replace the five static `<i class="fas fa-star"></i>` with a Razor loop over `item.Rating`
- Replace the hardcoded `"Excellent"` label with a dynamic star-count label (e.g. "5 Stars", "4 Stars") or omit it
- Uncomment and fix the `<span class="testimonial-tour">` to use `item.Designation` instead of the slug hack

#### Fix 4 — Sort testimonials by `Order` in HomeController
Change line 62 in `Controllers/HomeController.cs`:
```csharp
// Before
var testimonials = await _context.Testimonials
    .Take(6)
    .ToListAsync();

// After
var testimonials = await _context.Testimonials
    .OrderBy(x => x.Order)
    .Take(6)
    .ToListAsync();
```

#### Fix 5 — Render `TestimonialSubTitle` on the home page
Add below the `<h2 class="TitleDesign">` in the testimonials section:
```cshtml
@if (!string.IsNullOrWhiteSpace(Model.WebSetting.TestimonialSubTitle))
{
    <p class="section-subtitle">@Model.WebSetting.TestimonialSubTitle</p>
}
```

#### Fix 6 — Update admin Index view to show Designation and Rating columns
`Areas/FossTech/Views/Testimonials/Index.cshtml` currently only shows Image, Name, Review, Order. Add Designation and Rating columns to the table.
