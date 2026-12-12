# Implementation Plan — Testimonial Section Dynamic Fixes

**Font Awesome version in use:** FA 5+ (loaded as Font Awesome 6.5.2 via CDN on line 6566 of `Views/Home/Index.cshtml`).
- Filled star: `fas fa-star`
- Empty star: `far fa-star`

All items below are ordered by dependency. Items 1–2 must complete before any view or controller changes are made.

---

- [ ] 1. Add `Designation` and `Rating` properties to the `Testimonial` model.

      In `Models/Testimonial.cs`, add two new properties after the existing `Review` property:

      ```csharp
      public string Designation { get; set; }

      [DefaultValue(5)]
      public int Rating { get; set; } = 5;
      ```

      `Designation` is nullable (no `[Required]` attribute) so existing records won't break. `Rating` defaults to 5 so existing records display 5 stars without a migration data patch.

      **Files:** `Models/Testimonial.cs`

      **Verify:** `dotnet build "c:\FossTech\md.techuzon.com\md.techuzon.com.csproj"` — build must succeed with no errors.

---

- [ ] 2. Create and apply the EF Core migration for the two new columns.

      Run the following two commands from the project root:

      ```
      dotnet ef migrations add AddTestimonialDesignationRating --project "c:\FossTech\md.techuzon.com\md.techuzon.com.csproj"
      dotnet ef database update --project "c:\FossTech\md.techuzon.com\md.techuzon.com.csproj"
      ```

      This adds `Designation` (nvarchar, nullable) and `Rating` (int, not null, default 5) columns to the `Testimonials` table in the database.

      **Files:** `Migrations/` (auto-generated migration file and updated `ApplicationDbContextModelSnapshot.cs`)

      **Verify:** `dotnet ef database update` exits with code 0 and prints "Done." The migration file exists under `Migrations/` with the name pattern `*_AddTestimonialDesignationRating.cs`.

---

- [ ] 3. Add `Designation` and `Rating` fields to the Admin Create view.

      In `Areas/FossTech/Views/Testimonials/Create.cshtml`, insert two new `form-group` blocks **after** the existing `Order` field and **before** the submit button `form-group`. Follow the exact Bootstrap styling pattern used for the `Order` and `Review` fields:

      ```html
      <div class="form-group">
          <label asp-for="Designation" class="control-label"></label>
          <input asp-for="Designation" class="form-control" placeholder="e.g. Verified Traveler, Mumbai Guest" />
          <span asp-validation-for="Designation" class="text-danger"></span>
      </div>
      <div class="form-group">
          <label asp-for="Rating" class="control-label"></label>
          <input asp-for="Rating" class="form-control" type="number" min="1" max="5" />
          <span asp-validation-for="Rating" class="text-danger"></span>
      </div>
      ```

      **Files:** `Areas/FossTech/Views/Testimonials/Create.cshtml`

      **Verify:** `dotnet build "c:\FossTech\md.techuzon.com\md.techuzon.com.csproj"` — build passes. Navigate to `/FossTech/Testimonials/Create` in the running app and confirm both fields appear with correct labels.

---

- [ ] 4. Add `Designation` and `Rating` fields to the Admin Edit view.

      In `Areas/FossTech/Views/Testimonials/Edit.cshtml`, insert the same two `form-group` blocks after the existing `Order` field and before the submit button, using `asp-for` so values are pre-filled:

      ```html
      <div class="form-group">
          <label asp-for="Designation" class="control-label"></label>
          <input asp-for="Designation" class="form-control" placeholder="e.g. Verified Traveler, Mumbai Guest" />
          <span asp-validation-for="Designation" class="text-danger"></span>
      </div>
      <div class="form-group">
          <label asp-for="Rating" class="control-label"></label>
          <input asp-for="Rating" class="form-control" type="number" min="1" max="5" />
          <span asp-validation-for="Rating" class="text-danger"></span>
      </div>
      ```

      **Files:** `Areas/FossTech/Views/Testimonials/Edit.cshtml`

      **Verify:** `dotnet build` passes. Navigate to `/FossTech/Testimonials/Edit/1` and confirm both fields render pre-filled with the record's current values.

---

- [ ] 5. Update the Admin Edit POST action to save `Designation` and `Rating`.

      In `Areas/FossTech/Controllers/TestimonialsController.cs`, inside the `Edit` POST action, locate the block where field assignments are made to `thisMember` (currently lines ~148–152). Add two lines **after** `thisMember.Slug = testimonial.Slug;`:

      ```csharp
      thisMember.Designation = testimonial.Designation;
      thisMember.Rating = testimonial.Rating;
      ```

      No changes to the `Create` POST action are needed — it already uses `_context.Add(testimonial)` which persists all bound model properties automatically (EF Core will include the new columns once the migration is applied).

      **Files:** `Areas/FossTech/Controllers/TestimonialsController.cs`

      **Verify:** `dotnet build` passes. Edit a testimonial record, set a Designation and Rating, save, then re-open the edit form and confirm the values are persisted.

---

- [ ] 6a. Add `.OrderBy(x => x.Order)` to the testimonials query in `HomeController`.

      In `Controllers/HomeController.cs`, find the testimonials fetch (currently lines ~62–64):

      ```csharp
      var testimonials = await _context.Testimonials
          .Take(6)
          .ToListAsync();
      ```

      Replace it with:

      ```csharp
      var testimonials = await _context.Testimonials
          .OrderBy(x => x.Order)
          .Take(6)
          .ToListAsync();
      ```

      This makes the home page respect the admin-configured sort order, matching the behaviour already present in the admin Index action.

      **Files:** `Controllers/HomeController.cs`

      **Verify:** `dotnet build` passes.

---

- [ ] 6b. Replace hardcoded 5-star rating with a dynamic star loop in `Views/Home/Index.cshtml`.

      Locate the testimonial card's `.testimonial-rating` block (around line 5868–5877). Replace the entire block:

      ```html
      <div class="testimonial-rating">
          <span class="rating-label">Excellent</span>
          <div class="rating-stars">
              <i class="fas fa-star"></i>
              <i class="fas fa-star"></i>
              <i class="fas fa-star"></i>
              <i class="fas fa-star"></i>
              <i class="fas fa-star"></i>
          </div>
      </div>
      ```

      with the dynamic Razor version:

      ```cshtml
      <div class="testimonial-rating">
          <span class="rating-label">@item.Rating Stars</span>
          <div class="rating-stars">
              @for (int s = 1; s <= 5; s++)
              {
                  if (s <= item.Rating)
                  {
                      <i class="fas fa-star"></i>
                  }
                  else
                  {
                      <i class="far fa-star"></i>
                  }
              }
          </div>
      </div>
      ```

      **Font Awesome note:** The project loads FA 6.5.2 (line 6566). `fas fa-star` = filled, `far fa-star` = empty outline. Do NOT use `fa-star-o` (that is FA4 only).

      **Files:** `Views/Home/Index.cshtml`

      **Verify:** `dotnet build` passes. Home page renders filled stars for the rating value and empty stars for the remainder. A record with Rating=3 shows ★★★☆☆.

---

- [ ] 6c. Replace the commented-out designation span with dynamic rendering of `item.Designation`.

      In the same testimonial card's `card-body` section (around line 5884), find:

      ```cshtml
      <h4 class="testimonial-name">@item.Name</h4>
      <!-- <span class="testimonial-tour">@tourName</span> -->
      ```

      Replace with:

      ```cshtml
      <h4 class="testimonial-name">@item.Name</h4>
      @if (!string.IsNullOrWhiteSpace(item.Designation))
      {
          <span class="testimonial-tour">@item.Designation</span>
      }
      ```

      Also remove the now-unused `tourName` variable declaration that appears just above the `<div>` opening of each card (the `var tourName = ...` block). That Slug-based hack is no longer needed.

      **Files:** `Views/Home/Index.cshtml`

      **Verify:** `dotnet build` passes. Home page shows the Designation text below the reviewer's name when it is set, and renders nothing (no empty span) when it is blank.

---

- [ ] 6d. Render `TestimonialSubTitle` below the section heading in `Views/Home/Index.cshtml`.

      In the testimonials section, find the section-title wrapper (around line 5854):

      ```cshtml
      <div class="section-title-wrapper">
          <h2 class="TitleDesign">@FormatTitle(Model.WebSetting.TestimonialTitle)</h2>
      </div>
      ```

      Replace with:

      ```cshtml
      <div class="section-title-wrapper">
          <h2 class="TitleDesign">@FormatTitle(Model.WebSetting.TestimonialTitle)</h2>
          @if (!string.IsNullOrWhiteSpace(Model.WebSetting.TestimonialSubTitle))
          {
              <p class="section-subtitle">@Model.WebSetting.TestimonialSubTitle</p>
          }
      </div>
      ```

      **Files:** `Views/Home/Index.cshtml`

      **Verify:** `dotnet build` passes. Home page shows the subtitle text from the WebSettings admin panel below the section heading.

---

- [ ] 7. Add `Designation` and `Rating` columns to the Admin Testimonials Index table.

      In `Areas/FossTech/Views/Testimonials/Index.cshtml`, add two `<th>` entries to the `<thead>` row after the existing `Order` header and before the empty action-column `<th>`:

      ```html
      <th>Designation</th>
      <th>Rating</th>
      ```

      Add matching `<td>` entries in the `<tbody>` `@foreach` loop, after the `Order` cell and before the action links cell:

      ```html
      <td>@Html.DisplayFor(modelItem => item.Designation)</td>
      <td>@Html.DisplayFor(modelItem => item.Rating)</td>
      ```

      **Files:** `Areas/FossTech/Views/Testimonials/Index.cshtml`

      **Verify:** `dotnet build` passes. Navigate to `/FossTech/Testimonials` and confirm the table displays Designation and Rating columns alongside the existing Image, Name, Review, and Order columns.

---

## Dependency Order Summary

```
Item 1 (model) → Item 2 (migration) → Items 3, 4, 5 (admin views + controller) [can be done in parallel]
                                    → Items 6a–6d (home page fixes) [can be done in parallel after migration]
                                    → Item 7 (admin index view)
```

Items 3, 4, 5, 6a–6d, and 7 all depend on Items 1 and 2 completing first. Within that group they are independent of each other.
