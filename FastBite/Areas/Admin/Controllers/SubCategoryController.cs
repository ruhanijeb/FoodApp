using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using FastBite.Data;
using FastBite.Models;
using System.Collections.Generic;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FastBite.Models.Viewmodel;
using Microsoft.AspNetCore.Authorization;
using FastBite.Utility;

//using System.Web.Mvc;

namespace FastBite.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class SubCategoryController : Controller
    {
        private readonly ApplicationDbContext _db;

        public SubCategoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: SubCategories List
        public async Task<IActionResult> Index()
        {
            var subCategories = await _db.SubCategory
                .Include(s => s.category)
                .ToListAsync();
            return View(subCategories);
        }

        // GET: SubCategories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subCategory = await _db.SubCategory.FindAsync(id);
            if (subCategory == null)
            {
                return NotFound();
            }

            var model = new CategoryAndSubCategoryModel
            {
                subCategory = subCategory,
                categoryList = await _db.Category.ToListAsync(),
                SelectedCategoryId = subCategory.CategoryId,
                subCategoryList = await _db.SubCategory
                    .Select(s => s.Name)
                    .Distinct()
                    .ToListAsync()
            };

            return View(model);
        }

        // POST: SubCategories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryAndSubCategoryModel model)
        {
            if (id != model.subCategory.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if subcategory with same name already exists in this category
                    var exists = await _db.SubCategory
                        .AnyAsync(s => s.Name == model.subCategory.Name
                                    && s.CategoryId == model.SelectedCategoryId
                                    && s.Id != model.subCategory.Id);

                    if (exists)
                    {
                        ModelState.AddModelError("", "SubCategory already exists under this category");
                        model.categoryList = await _db.Category.ToListAsync();
                        model.subCategoryList = await _db.SubCategory
                            .Select(s => s.Name)
                            .Distinct()
                            .ToListAsync();
                        return View(model);
                    }

                    model.subCategory.CategoryId = model.SelectedCategoryId;
                    _db.Update(model.subCategory);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubCategoryExists(model.subCategory.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            model.categoryList = await _db.Category.ToListAsync();
            model.subCategoryList = await _db.SubCategory
                .Select(s => s.Name)
                .Distinct()
                .ToListAsync();
            return View(model);
        }

        private bool SubCategoryExists(int id)
        {
            return _db.SubCategory.Any(e => e.Id == id);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subCategory = await _db.SubCategory
                .Include(s => s.category)  // Include category for display
                .FirstOrDefaultAsync(m => m.Id == id);

            if (subCategory == null)
            {
                return NotFound();
            }

            return View(subCategory);
        }

        // POST: SubCategories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subCategory = await _db.SubCategory.FindAsync(id);
            if (subCategory == null)
            {
                return NotFound();
            }

            _db.SubCategory.Remove(subCategory);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}