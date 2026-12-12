# About Us Dynamic Fields — Implementation Plan

> Source of truth: investigation report at `.agents/tasks/aboutus-investigation.md`  
> Project file: `c:\FossTech\md.techuzon.com\md.techuzon.com.csproj`  
> All line numbers are 1-indexed and verified against the actual files.

---

## Step-by-step checklist

- [ ] 1. **Add 6 new properties to `Models/AboutUs.cs`**

  **File:** `c:\FossTech\md.techuzon.com\Models\AboutUs.cs`

  After line 15 (`public string WhyUs { get; set; }`), insert the following six properties:

  ```csharp
  public string SmallImage { get; set; }
  public string PillTitle { get; set; }
  public string PillSubTitle { get; set; }
  public string DiscoverLabel { get; set; }
  public string PolaroidCaption { get; set; }
  public string ClosingQuote { get; set; }
  ```

  The final property block (lines 8–21) should read:

  ```csharp
  public int AboutUsId { get; set; }

  [Required]
  public string Title  { get; set; }

  public string Description { get; set; }
  public string Keywords { get; set; }
  public string Image { get; set; }
  public string Video { get; set; }
  public string Slug { get; set; }

  public string WhyUs { get; set; }
  public string Vision { get; set; }
  public string Mission { get; set; }
  public string SmallImage { get; set; }
  public string PillTitle { get; set; }
  public string PillSubTitle { get; set; }
  public string DiscoverLabel { get; set; }
  public string PolaroidCaption { get; set; }
  public string ClosingQuote { get; set; }
  public int SortOrder { get; set; }
  ```

  **Verify:** `dotnet build "c:\FossTech\md.techuzon.com\md.techuzon.com.csproj"` — zero errors.

---

- [ ] 2. **Run EF Core migration to add the new columns**

  ```powershell
  dotnet ef migrations add AddAboutUsOverlayFields --project "c:\FossTech\md.techuzon.com\md.techuzon.com.csproj"
  dotnet ef database update --project "c:\FossTech\md.techuzon.com\md.techuzon.com.csproj"
  ```

  Depends on step 1 (model must compile first).

  **Verify:** Both commands exit with code 0. A new migration file appears under `Migrations/` named `*_AddAboutUsOverlayFields.cs`. Check it contains `AddColumn` calls for all six new fields.

---

- [ ] 3. **Add the 6 new fields to the Admin Edit view**

  **File:** `c:\FossTech\md.techuzon.com\Areas\FossTech\Views\AboutUs\Edit.cshtml`

  After the existing Image upload block (lines 32–37, which end with `</div>` after the `<span asp-validation-for="Image" ...>`), insert the following block before the blank lines that lead into the Mission field:

  ```html
  <div class="form-group">
      <label for="smallImage" class="control-label">Small / Polaroid Image</label>
      @if (!string.IsNullOrWhiteSpace(Model.SmallImage))
      {
          <div class="mb-2">
              <img src="@Model.SmallImage" alt="Current small image" style="max-height:120px;" />
          </div>
      }
      <input accept="image/*" name="smallImage" type="file" class="form-control" />
  </div>
  <div class="form-group">
      <label class="control-label">Pill Title (e.g. Iconic Places)</label>
      <input asp-for="PillTitle" class="form-control" />
  </div>
  <div class="form-group">
      <label class="control-label">Pill Sub Title (e.g. Unforgettable Experiences)</label>
      <input asp-for="PillSubTitle" class="form-control" />
  </div>
  <div class="form-group">
      <label class="control-label">Discover Label (e.g. Discover Mumbai)</label>
      <input asp-for="DiscoverLabel" class="form-control" />
  </div>
  <div class="form-group">
      <label class="control-label">Polaroid Caption (e.g. Same City Different Stories)</label>
      <input asp-for="PolaroidCaption" class="form-control" />
  </div>
  <div class="form-group">
      <label asp-for="ClosingQuote" class="control-label">Closing Quote</label>
      <textarea asp-for="ClosingQuote" class="form-control" rows="3"></textarea>
  </div>
  ```

  Insert location: immediately after the closing `</div>` of the Image form-group (after the `<span asp-validation-for="Image"...>` span), before the first blank line block that separates it from the Mission group. In the current file this is after line 37 (the `</div>` that closes the Image form-group).

  **Verify:** `dotnet build` — zero errors. Navigate to the Edit page in the browser — all 6 new fields are visible.

---

- [ ] 4. **Add the 6 new fields to the Admin Create view**

  **File:** `c:\FossTech\md.techuzon.com\Areas\FossTech\Views\AboutUs\Create.cshtml`

  After the Image upload block (lines 32–37, same structure as Edit — ends with the `</div>` closing the Image form-group), insert the same block but **without** the existing-image preview (no `Model.SmallImage` preview on Create):

  ```html
  <div class="form-group">
      <label for="smallImage" class="control-label">Small / Polaroid Image</label>
      <input accept="image/*" name="formSmallImage" type="file" class="form-control" />
  </div>
  <div class="form-group">
      <label class="control-label">Pill Title (e.g. Iconic Places)</label>
      <input asp-for="PillTitle" class="form-control" />
  </div>
  <div class="form-group">
      <label class="control-label">Pill Sub Title (e.g. Unforgettable Experiences)</label>
      <input asp-for="PillSubTitle" class="form-control" />
  </div>
  <div class="form-group">
      <label class="control-label">Discover Label (e.g. Discover Mumbai)</label>
      <input asp-for="DiscoverLabel" class="form-control" />
  </div>
  <div class="form-group">
      <label class="control-label">Polaroid Caption (e.g. Same City Different Stories)</label>
      <input asp-for="PolaroidCaption" class="form-control" />
  </div>
  <div class="form-group">
      <label asp-for="ClosingQuote" class="control-label">Closing Quote</label>
      <textarea asp-for="ClosingQuote" class="form-control" rows="3"></textarea>
  </div>
  ```

  Note: `name="formSmallImage"` matches what the Create POST action parameter will be named (step 5).

  **Verify:** `dotnet build` — zero errors.

---

- [ ] 5. **Update the Admin Controller — Edit POST and Create POST**

  **File:** `c:\FossTech\md.techuzon.com\Areas\FossTech\Controllers\AboutUsController.cs`

  ### 5a. Edit POST — signature (line 103)

  Change:
  ```csharp
  public async Task<IActionResult> Edit(int id, IFormFile image, AboutUs post)
  ```
  To:
  ```csharp
  public async Task<IActionResult> Edit(int id, IFormFile image, IFormFile smallImage, AboutUs post)
  ```

  ### 5b. Edit POST — upload SmallImage and assign all new fields

  After the closing `}` of the existing `if (image != null)` block (currently around line 130, just before `try {`), insert a new upload block plus field assignments inside the `try` block.

  The existing `if (image != null) { ... thisPost.Image = ...; }` block ends, then comes the `try {` block. Inside the `try` block, after the existing assignments (`thisPost.Description`, `thisPost.Title`, etc.), add:

  ```csharp
  if (smallImage != null)
  {
      var smallImageName = Guid.NewGuid() + Path.GetExtension(smallImage.FileName);

      if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/Abouts")))
      {
          Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/Abouts"));
      }

      var smallSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/Abouts", smallImageName);

      await using (var stream = new FileStream(smallSavePath, FileMode.Create))
      {
          smallImage.CopyTo(stream);
      }

      thisPost.SmallImage = $"/img/Abouts/{smallImageName}";
  }
  ```

  Then inside the `try` block, after the existing field assignments and before `_context.Update(thisPost);`, add:

  ```csharp
  thisPost.WhyUs = post.WhyUs;
  thisPost.PillTitle = post.PillTitle;
  thisPost.PillSubTitle = post.PillSubTitle;
  thisPost.DiscoverLabel = post.DiscoverLabel;
  thisPost.PolaroidCaption = post.PolaroidCaption;
  thisPost.ClosingQuote = post.ClosingQuote;
  ```

  The complete Edit POST `try` block after this change should be:

  ```csharp
  try
  {
      thisPost.Description = post.Description;
      thisPost.Title = post.Title;
      thisPost.Keywords = post.Keywords;
      thisPost.Slug = post.Slug;
      thisPost.SortOrder = post.SortOrder;
      thisPost.Video = post.Video;
      thisPost.Vision = post.Vision;
      thisPost.Mission = post.Mission;
      thisPost.WhyUs = post.WhyUs;
      thisPost.PillTitle = post.PillTitle;
      thisPost.PillSubTitle = post.PillSubTitle;
      thisPost.DiscoverLabel = post.DiscoverLabel;
      thisPost.PolaroidCaption = post.PolaroidCaption;
      thisPost.ClosingQuote = post.ClosingQuote;
      _context.Update(thisPost);
      await _context.SaveChangesAsync();
  }
  ```

  ### 5c. Create POST — signature (line 68)

  Change:
  ```csharp
  public async Task<IActionResult> Create(IFormFile formImage, AboutUs aboutUs)
  ```
  To:
  ```csharp
  public async Task<IActionResult> Create(IFormFile formImage, IFormFile formSmallImage, AboutUs aboutUs)
  ```

  ### 5d. Create POST — upload SmallImage and assign all new fields

  After the line `aboutUs.Image = $"/img/Abouts/{imageName}";` (currently around line 90), insert:

  ```csharp
  if (formSmallImage != null)
  {
      var smallImageName = Guid.NewGuid() + Path.GetExtension(formSmallImage.FileName);

      if (!Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/Abouts")))
      {
          Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/Abouts"));
      }

      var smallSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/Abouts", smallImageName);

      await using (var stream = new FileStream(smallSavePath, FileMode.Create))
      {
          formSmallImage.CopyTo(stream);
      }

      aboutUs.SmallImage = $"/img/Abouts/{smallImageName}";
  }
  ```

  The five text fields (`PillTitle`, `PillSubTitle`, `DiscoverLabel`, `PolaroidCaption`, `ClosingQuote`) come from the form via model binding on `aboutUs` directly (they are properties of `AboutUs`), so no extra assignment is needed as long as the form field names match the model properties — which they do since the Create view uses `asp-for="PillTitle"` etc.

  **Verify:** `dotnet build` — zero errors.

---

- [ ] 6. **Replace hardcoded About Us strings in the Home view**

  **File:** `c:\FossTech\md.techuzon.com\Views\Home\Index.cshtml`

  Make these 5 targeted replacements (use exact text to locate each block):

  ### 6a. `about-closing-quote` (lines 1018–1022)

  Replace:
  ```html
  <div class="about-closing-quote">
                      Explore Mumbai with us and<br />
                      create memories that last a lifetime!
                      <span class="about-quote-underline"></span>
                  </div>
  ```
  With:
  ```html
  <div class="about-closing-quote">
                      @(Model.AboutUs?.ClosingQuote ?? "Explore Mumbai with us and create memories that last a lifetime!")
                      <span class="about-quote-underline"></span>
                  </div>
  ```

  Note: The original hardcoded text has a `<br />` mid-sentence. The dynamic version removes the hardcoded `<br />` and lets the admin enter the full text as a single string (CSS handles wrapping). If line-break control is needed in the closing quote, the admin can enter `\n` and the template can call `.Replace("\n", "<br/>")` — but keep it simple for now: no `<br />` in the dynamic output.

  ### 6b. `about-discover-label` (lines 1044–1047)

  Replace:
  ```html
  <div class="about-discover-label">
                              Discover<br />Mumbai
                          </div>
  ```
  With:
  ```html
  <div class="about-discover-label">
                              @Html.Raw((Model.AboutUs?.DiscoverLabel ?? "Discover\nMumbai").Replace("\n", "<br/>"))
                          </div>
  ```

  ### 6c. `pill-title` and `pill-sub` (lines 1050–1051)

  Replace:
  ```html
  <div class="pill-title">Iconic Places</div>
                                  <div class="pill-sub">Unforgettable Experiences</div>
  ```
  With:
  ```html
  <div class="pill-title">@(Model.AboutUs?.PillTitle ?? "Iconic Places")</div>
                                  <div class="pill-sub">@(Model.AboutUs?.PillSubTitle ?? "Unforgettable Experiences")</div>
  ```

  ### 6d. Polaroid `<img>` (line 1059)

  Replace:
  ```html
  <img src="/images/about-polaroid-cst.png" alt="Chhatrapati Shivaji Terminus Mumbai" class="about-polaroid-img" />
  ```
  With:
  ```html
  <img src="@(!string.IsNullOrWhiteSpace(Model.AboutUs?.SmallImage) ? Model.AboutUs.SmallImage : "/images/about-polaroid-cst.png")" alt="Chhatrapati Shivaji Terminus Mumbai" class="about-polaroid-img" />
  ```

  ### 6e. `about-polaroid-caption` (lines 1059–1062)

  Replace:
  ```html
  <div class="about-polaroid-caption">
                              Same City<br />Different Stories
                          </div>
  ```
  With:
  ```html
  <div class="about-polaroid-caption">
                              @Html.Raw((Model.AboutUs?.PolaroidCaption ?? "Same City\nDifferent Stories").Replace("\n", "<br/>"))
                          </div>
  ```

  **Verify:** `dotnet build` — zero errors.

---

- [ ] 7. **Final build verification**

  ```powershell
  dotnet build "c:\FossTech\md.techuzon.com\md.techuzon.com.csproj"
  ```

  Expected: `Build succeeded. 0 Error(s).`

  Then manually browse the home page and confirm:
  - The About Us section renders correctly with the fallback strings when no DB values are set.
  - The Admin Edit page shows all 6 new fields and the small-image preview.
  - Saving the Edit form updates all 6 fields in the DB (including WhyUs, which was silently dropped before).
  - Creating a new AboutUs record via the Create form saves all 6 new fields.

---

## Dependency order summary

| Step | Depends on |
|------|-----------|
| 1. Model properties | — |
| 2. EF migration | Step 1 (model must compile) |
| 3. Edit view fields | Step 1 (needs model properties for `asp-for`) |
| 4. Create view fields | Step 1 |
| 5. Controller changes | Steps 1 & 2 |
| 6. Home view changes | Step 1 (needs model properties) |
| 7. Final build | All steps |

Steps 3, 4, and 6 are independent of step 2 (migration) and can be done in any order after step 1.

---

## Key facts from codebase exploration

- **Project file:** `md.techuzon.com.csproj` (confirmed by `Get-ChildItem`)
- **Image upload path:** `wwwroot/img/Abouts/` — confirmed in controller lines 81–91 (Create) and lines 110–128 (Edit)
- **Naming pattern:** `Guid.NewGuid() + Path.GetExtension(file.FileName)`
- **Stored path format:** `/img/Abouts/{imageName}` (URL path, not file system path)
- **WhyUs bug:** Edit POST assigns `Title`, `Description`, `Keywords`, `Slug`, `SortOrder`, `Video`, `Vision`, `Mission` but never `WhyUs` — confirmed at lines 136–144 of the controller. Fixed in step 5b.
- **Exact line numbers for home view edits:** closing-quote=1018, discover-label=1044, pill-title=1050, pill-sub=1051, polaroid-img=1059, polaroid-caption=1059 (caption div starts at 1059 after the img)
- **`about-quote-underline` span** inside the closing-quote div must be preserved — included in step 6a replacement.
