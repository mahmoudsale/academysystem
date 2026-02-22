using Academy.Model.Dto.Document;
using Academy.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Academy.MVC.Controllers
{
    public class DocumentController : BaseController
    {
        private readonly IServiceWrapper service;

        public DocumentController(IServiceWrapper service)
        {
            this.service = service;
        }

        // Document Category Actions
        public IActionResult DocumentCategoryIndex()
        {
            return View();
        }

        public async Task<IActionResult> LoadAllDocumentCategories()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int pageNumber = (skip / pageSize) + 1;

            var result = await service.DocumentService.GetAllDocumentCategories(new DocumentCategorySearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue
            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }

        public IActionResult DocumentCategoryCreate()
        {
            return View(new DocumentCategoryDto());
        }

        [HttpPost]
        public async Task<IActionResult> DocumentCategoryCreate(DocumentCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.DocumentService.InsertDocumentCategory(dto);
            if (result.Success)
            {
                return RedirectToAction(nameof(DocumentCategoryIndex));
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
        }

        public async Task<IActionResult> DocumentCategoryUpdate(int Id)
        {
            var result = await service.DocumentService.GetDocumentCategoryById(Id);
            if (result.Success && result.Data != null)
            {
                var dto = new DocumentCategoryDto
                {
                    Id = result.Data.Id,
                    TitleAr = result.Data.TitleAr,
                    TitleEng = result.Data.TitleEng
                };
                return View(dto);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> DocumentCategoryUpdate(DocumentCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.DocumentService.UpdateDocumentCategory(dto);
            if (result.Success)
            {
                return RedirectToAction(nameof(DocumentCategoryIndex));
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DocumentCategoryDelete(int Id)
        {
            var result = await service.DocumentService.DeleteDocumentCategory(Id);
            return Json(new { success = result.Success, message = result.Message });
        }

        // Document Actions
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> LoadAllDocuments()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;
            int pageNumber = (skip / pageSize) + 1;

            var result = await service.DocumentService.GetAllDocuments(new DocumentSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue
            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }

        public async Task<IActionResult> Create()
        {
            var model = new DocumentDto
            {
                DocumentCategoryList = await GetDocumentCategoryList()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DocumentDto dto)
        {
            dto.DocumentCategoryList = await GetDocumentCategoryList();
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = string.Join("<br>", errors) });
            }
            var result = await service.DocumentService.InsertDocument(dto);
            if (result.Success)
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, message = result.Message });
            }
        }

        public async Task<IActionResult> Update(int Id)
        {
            var result = await service.DocumentService.GetDocumentById(Id);
            if (result.Success && result.Data != null)
            {
                var dto = new DocumentDto
                {
                    Id = result.Data.Id,
                    TitleAr = result.Data.TitleAr,
                    TitleEng = result.Data.TitleEng,
                    DescriptionAr = result.Data.DescriptionAr,
                    DescriptionEng = result.Data.DescriptionEng,
                    DocumentCategoryId = result.Data.DocumentCategoryId,
                    DocumentCategoryList = await GetDocumentCategoryList()
                };
                return View(dto);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Update(DocumentDto dto)
        {
            dto.DocumentCategoryList = await GetDocumentCategoryList();
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.DocumentService.UpdateDocument(dto);
            if (result.Success)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int Id)
        {
            var result = await service.DocumentService.DeleteDocument(Id);
            return Json(new { success = result.Success, message = result.Message });
        }

        private async Task<List<SelectListItem>> GetDocumentCategoryList()
        {
            var categories = await service.DocumentService.GetAllDocumentCategories(new DocumentCategorySearchDto { PageSize = -1 });
            return categories.Data.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.TitleAr
            }).ToList();
        }
    }
}
