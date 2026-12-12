# Blog Section UI Redesign — Implementation Plan

**File to edit:** `c:\FossTech\md.techuzon.com\Views\Home\Index.cshtml`  
**Total lines in file:** 14 423  
**Blog section scope:** lines 9683–10057 (inside `@if (Model.WebSetting.Blog) { … }`)

---

## Background & Design Decisions

### Eyebrow pill pattern
The page uses two pill styles for section eyebrows:
- **Line-flanked label** (`fg-eyebrow-row` / `fg-eyebrow-line` / `fg-eyebrow-text`): used in Gallery (line 7604) and Testimonials (line 11417). This is a simple line + uppercase text + line pattern with no background colour.
- **Solid-background pill** (`hb-steps-eyebrow`, lines 753–764): inline-block, `background: #fff7ed`, `border: 1px solid #fed7aa`, `color: #c2410c`, `border-radius: 999px`, `padding: 5px 14px`. This is the orange solid-pill eyebrow used for section labels.

**Decision:** replace the current `blog-eyebrow` (line + text + line pattern) with the solid orange pill matching `hb-steps-eyebrow`. Use `background: #f7971e`, `color: #ffffff` (solid orange, white text as required), `border: none`, `border-radius: 999px`, `padding: 5px 16px`, `font-size: 11px`, `font-weight: 800`, `letter-spacing: 1.5px`, `text-transform: uppercase`. This matches the brief ("like other section eyebrow pills") and is more visually prominent.

### View All Blogs button style
Two reference patterns found:
- `ed-td-all-btn` (line 1215): dark filled pill (`background: #141414`), uppercase, `font-size: 11.5px`, `letter-spacing: 1.2px`, `border-radius: 999px`, hover → `#ea580c`.
- `tm-viewmore-btn` (line 11624): outlined button (`border: 2px solid #0b4666`), `background: transparent`, `color: #0b4666`, `border-radius: 8px`, `font-size: 13px`, hover → filled `#0b4666` / white.

**Decision:** match `tm-viewmore-btn` exactly — outlined `border: 2px solid #0b4666`, `background: transparent`, `color: #0b4666`, `border-radius: 8px`, `padding: 10px 22px`, `font-size: 13px`, `font-weight: 700`. Hover fills `#0b4666` background with white text. The brief says "outlined dark button matching `tm-viewmore-btn` / `ed-td-all-btn` style" — tm-viewmore is explicitly outlined, which better matches "outlined dark" than ed-td-all-btn's filled style.

### Date badge
Current badge uses `background: rgba(9, 35, 50, 0.78)` (semi-transparent dark). Brief requires white background with box-shadow and pill shape. Change to `background: #ffffff`, `color: #09425a`, `box-shadow: 0 2px 8px rgba(0,0,0,0.15)`, `border-radius: 20px`, remove `backdrop-filter`.

---

## Plan Items

- [ ] 1. **Replace the blog `<style>` block (lines 9685–9902)**

  Replace the entire `<style>` block from line 9685 (`                <style>`) through line 9902 (`                </style>`) with the updated CSS below.  
  **No change to any Razor/C# logic, model binding, or section toggle.**

  **Files:** `Views\Home\Index.cshtml`, lines 9685–9902

  **New `<style>` block content (verbatim replacement):**

  ```html
              <style>
                  /* ===== BLOG & UPDATES SECTION ===== */
                  .blog-updates-section {
                      padding: 75px 0 65px;
                      background: #f8fafc;
                      font-family: inherit;
                  }

                  .blog-header-row {
                      display: flex;
                      align-items: flex-end;
                      justify-content: space-between;
                      margin-bottom: 38px;
                      gap: 20px;
                      flex-wrap: wrap;
                  }

                  .blog-header-left {
                      max-width: 650px;
                  }

                  /* Eyebrow pill — solid orange, matches hb-steps-eyebrow pattern */
                  .blog-eyebrow {
                      display: inline-block;
                      background: #f7971e;
                      color: #ffffff;
                      font-size: 11px;
                      font-weight: 800;
                      letter-spacing: 1.5px;
                      text-transform: uppercase;
                      padding: 5px 16px;
                      border-radius: 999px;
                      margin-bottom: 12px;
                  }

                  .blog-main-title {
                      font-size: 34px;
                      font-weight: 800;
                      color: #09425A;
                      line-height: 1.25;
                      margin: 0 0 8px;
                  }

                  .blog-main-desc {
                      font-size: 15px;
                      color: #64748b;
                      margin: 0;
                      line-height: 1.6;
                  }

                  /* Outlined dark button — matches tm-viewmore-btn */
                  .btn-view-all-blogs {
                      display: inline-flex;
                      align-items: center;
                      gap: 6px;
                      padding: 10px 22px;
                      background: transparent;
                      border: 2px solid #0b4666;
                      color: #0b4666 !important;
                      border-radius: 8px;
                      font-size: 13px;
                      font-weight: 700;
                      letter-spacing: 0.5px;
                      text-decoration: none !important;
                      transition: background 0.2s, color 0.2s;
                      white-space: nowrap;
                  }

                  .btn-view-all-blogs:hover {
                      background: #0b4666;
                      color: #ffffff !important;
                      text-decoration: none;
                  }

                  /* Blog Cards */
                  .blog-cards-row {
                      margin-top: 5px;
                  }

                  .blog-clean-card {
                      background: #ffffff;
                      border-radius: 14px;
                      border: 1px solid #eef2f6;
                      border-top: 3px solid transparent;
                      box-shadow: 0 4px 24px rgba(0, 0, 0, 0.07);
                      overflow: hidden;
                      height: 100%;
                      display: flex;
                      flex-direction: column;
                      transition: all 0.35s cubic-bezier(0.4, 0, 0.2, 1);
                  }

                  .blog-clean-card:hover {
                      transform: translateY(-6px);
                      box-shadow: 0 18px 40px rgba(9, 66, 90, 0.13);
                      border-top-color: #f7971e;
                      border-color: #e2e8f0;
                  }

                  .blog-card-img-wrap {
                      position: relative;
                      height: 240px;
                      overflow: hidden;
                      background: #f1f5f9;
                  }

                  .blog-card-img {
                      width: 100%;
                      height: 100%;
                      object-fit: cover;
                      display: block;
                      transition: transform 0.6s ease, filter 0.6s ease;
                  }

                  .blog-clean-card:hover .blog-card-img {
                      transform: scale(1.07);
                      filter: brightness(0.85);
                  }

                  /* Date badge — white pill with shadow */
                  .blog-card-date-badge {
                      position: absolute;
                      bottom: 14px;
                      left: 14px;
                      background: #ffffff;
                      color: #09425a;
                      font-size: 12px;
                      font-weight: 600;
                      padding: 4px 14px;
                      border-radius: 20px;
                      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15);
                      letter-spacing: 0.3px;
                      pointer-events: none;
                  }

                  .blog-card-content {
                      padding: 22px 22px 24px;
                      display: flex;
                      flex-direction: column;
                      justify-content: space-between;
                      flex-grow: 1;
                  }

                  .blog-card-heading {
                      font-size: 19px;
                      font-weight: 800;
                      color: #0b4666;
                      line-height: 1.4;
                      margin: 0 0 18px;
                      min-height: 52px;
                  }

                  .blog-card-heading a {
                      color: #0b4666;
                      text-decoration: none !important;
                      transition: color 0.2s ease;
                      display: -webkit-box;
                      -webkit-line-clamp: 2;
                      -webkit-box-orient: vertical;
                      overflow: hidden;
                  }

                  .blog-card-heading a:hover {
                      color: #f7971e;
                  }

                  .blog-card-read-link {
                      color: #f7971e;
                      font-size: 14.5px;
                      font-weight: 700;
                      text-decoration: none !important;
                      display: inline-flex;
                      align-items: center;
                      gap: 6px;
                      transition: gap 0.2s ease, color 0.2s ease;
                      margin-top: auto;
                  }

                  .blog-card-read-link i {
                      font-size: 13px;
                      transition: transform 0.2s ease;
                  }

                  .blog-card-read-link:hover {
                      color: #09425A;
                      text-decoration: underline !important;
                      gap: 10px;
                  }

                  .blog-card-read-link:hover i {
                      transform: translateX(3px);
                  }

                  @@media (max-width: 768px) {
                      .blog-header-row {
                          flex-direction: column;
                          align-items: flex-start;
                          gap: 16px;
                          margin-bottom: 28px;
                      }
                      .blog-main-title {
                          font-size: 24px;
                      }
                      .blog-card-img-wrap {
                          height: 190px;
                      }
                      .blog-card-heading {
                          font-size: 17px;
                          min-height: auto;
                      }
                  }
              </style>
  ```

  **Verify:** Open the page in a browser (or `dotnet run`) and confirm: (a) the blog section background is `#f8fafc` (light grey-white, not pure white), (b) the eyebrow is a solid orange pill with white text, (c) the "View All Blogs" button is outlined dark navy, (d) cards have an orange top border on hover, (e) image height is taller (240 px), (f) date badge is white with shadow.

---

- [ ] 2. **Replace the header row HTML (lines 9936–9951)**

  Replace the existing `<div class="blog-header-row" …>` block (lines 9936–9951) with the updated HTML below. The only content change is:
  - Remove the two `blog-eyebrow-line` `<span>` elements (they flanked the text; the pill now has no flanking lines).
  - Change the eyebrow `<div class="blog-eyebrow">` to a plain `<span class="blog-eyebrow">` (block-level pill, same as `hb-steps-eyebrow` pattern).
  - Shorten the title: "Latest Updates &amp; Travel Tips" → "Travel Tips &amp; Updates"
  - Shorten the subtitle: current text → "Guides, tips and city updates."
  - The "View All Blogs" link Razor tag helper is unchanged.

  **Current lines 9936–9951 (to replace):**
  ```
                          <div class="blog-header-row" data-aos="fade-up">
                              <div class="blog-header-left">
                                  <div class="blog-eyebrow">
                                      <span class="blog-eyebrow-line"></span>
                                      <span class="blog-eyebrow-text">OUR BLOGS</span>
                                      <span class="blog-eyebrow-line"></span>
                                  </div>
                                  <h2 class="blog-main-title">Latest Updates &amp; Travel Tips</h2>
                                  <p class="blog-main-desc">Stay informed with our latest travel guides, tips and city updates.</p>
                              </div>
                              <div class="blog-header-right">
                                  <a asp-controller="Blog" asp-action="Index" class="btn-view-all-blogs">
                                      View All Blogs <i class="fas fa-arrow-right"></i>
                                  </a>
                              </div>
                          </div>
  ```

  **New content:**
  ```html
                          <div class="blog-header-row" data-aos="fade-up">
                              <div class="blog-header-left">
                                  <span class="blog-eyebrow">OUR BLOGS</span>
                                  <h2 class="blog-main-title">Travel Tips &amp; Updates</h2>
                                  <p class="blog-main-desc">Guides, tips and city updates.</p>
                              </div>
                              <div class="blog-header-right">
                                  <a asp-controller="Blog" asp-action="Index" class="btn-view-all-blogs">
                                      View All Blogs <i class="fas fa-arrow-right ms-1"></i>
                                  </a>
                              </div>
                          </div>
  ```

  **Files:** `Views\Home\Index.cshtml`, lines 9936–9951  
  **Verify:** Reload page — orange solid pill "OUR BLOGS" appears above a shorter title/subtitle, with the outlined navy "View All Blogs" button aligned to the right on desktop.

---

- [ ] 3. **No changes needed to the dynamic blog card loop (lines 9957–9981)**

  The dynamic `@foreach` card loop (lines 9957–9981) already uses `blog-clean-card`, `blog-card-img-wrap`, `blog-card-img`, `blog-card-date-badge`, `blog-card-heading`, and `blog-card-read-link` — all CSS classes that are being restyled in item 1. The HTML structure and all Razor bindings stay exactly as-is.

  **Confirm:** No edits to lines 9957–9981.

---

- [ ] 4. **No changes needed to the static fallback card blocks (lines 9984–10052)**

  The three static fallback cards (lines 9984–10052) also use the same CSS class names. They will pick up all visual changes automatically from the CSS replacement in item 1.

  **Confirm:** No edits to lines 9984–10052.

---

## Summary of all CSS changes (item 1 reference)

| Property / Selector | Old value | New value |
|---|---|---|
| `.blog-updates-section` background | `#ffffff` | `#f8fafc` |
| `.blog-eyebrow` | flex + line elements, plain text color | `display: inline-block`, `background: #f7971e`, `color: #ffffff`, `border-radius: 999px`, `padding: 5px 16px` |
| `.blog-eyebrow-line`, `.blog-eyebrow-text` | present | **removed** (no longer used) |
| `.blog-main-title` font-size | `32px` | `34px` |
| `.btn-view-all-blogs` | filled `#07233b` background | outlined `border: 2px solid #0b4666`, `background: transparent`, `color: #0b4666` |
| `.btn-view-all-blogs:hover` | `background: #0066cc` | `background: #0b4666`, `color: #ffffff` |
| `.blog-clean-card` border-radius | `20px` | `14px` |
| `.blog-clean-card` box-shadow | `0 4px 20px rgba(0,0,0,0.04)` | `0 4px 24px rgba(0,0,0,0.07)` |
| `.blog-clean-card` border-top | (none) | `3px solid transparent` |
| `.blog-clean-card:hover` border-top-color | — | `#f7971e` |
| `.blog-card-img-wrap` height | `220px` | `240px` |
| `.blog-card-img` hover transform | `scale(1.08)` | `scale(1.07)` |
| `.blog-card-img` hover filter | (none) | `brightness(0.85)` |
| `.blog-card-img` transition | `transform 0.6s ease` | `transform 0.6s ease, filter 0.6s ease` |
| `.blog-card-date-badge` background | `rgba(9,35,50,0.78)` dark | `#ffffff` white |
| `.blog-card-date-badge` color | `#ffffff` | `#09425a` |
| `.blog-card-date-badge` box-shadow | (none) | `0 2px 8px rgba(0,0,0,0.15)` |
| `.blog-card-date-badge` backdrop-filter | `blur(6px)` | **removed** |
| `.blog-card-date-badge` border | `1px solid rgba(255,255,255,0.15)` | **removed** |
| `.blog-card-heading` font-size | `18.5px` | `19px` |
| `.blog-card-heading` color (direct) | — | `#0b4666` (added directly on `.blog-card-heading`) |
| `.blog-card-heading a` color | `#09425A` | `#0b4666` |
| `.blog-card-read-link` color | `#0056b3` | `#f7971e` |
| `.blog-card-read-link:hover` text-decoration | (not set) | `underline !important` |
| `.blog-card-read-link:hover` color | `#09425A` | `#09425A` (unchanged) |

---

## Verification

After completing items 1 and 2 (the only two edits):

1. Build: `dotnet build` from the solution root — zero errors.
2. Run: `dotnet run` and open the homepage.
3. Navigate to the blog section and confirm visually:
   - Section background is light `#f8fafc` (not pure white).
   - Eyebrow is a solid orange rounded pill "OUR BLOGS" with white text.
   - Title and subtitle are shorter.
   - "View All Blogs" is an outlined dark-navy button (not filled).
   - Each blog card has `border-radius: 14px` and orange top-border on hover.
   - Image area is 240 px tall; on hover image scales to 1.07× and dims.
   - Date badge is white with shadow.
   - "Read More" link is orange.
   - On tablet (≤768 px): header row stacks vertically; title is 24 px.
   - On mobile (≤576 px / Bootstrap col-12): single column layout retained.
4. Confirm zero Razor/C# compilation errors (no model, controller, or toggle logic was touched).
